Imports System.IO
Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Text
Imports System.Text.Encodings.Web
Imports System.Text.Json
Imports System.Text.Json.Serialization
Imports System.Threading

Partial Public Class ChatClient
    Implements IDisposable

    Private ReadOnly http As HttpClient
    Private ReadOnly ownHttpClient As Boolean

    Private ReadOnly clientOptions As ChatClientOptions
    Private ReadOnly generationOptions As ChatGenerationOptions

    Private ReadOnly jsonOptions As New JsonSerializerOptions With {
            .DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            .Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            .WriteIndented = True
        }

    Private Function MapRole(role As ChatRole) As String
        Select Case role
            Case ChatRole.Assistant
                Return "assistant"
            Case ChatRole.System
                Return "system"
            Case Else
                Return "user"
        End Select
    End Function

    ''' <summary>
    ''' Подготовить объект запроса по настройкам генерации ответов моделью
    ''' </summary>
    Private Function PrepareModelRequest(Messages As IEnumerable(Of ChatMessage), IsStream As Boolean) As ModelRequest
        Dim reqMessages = Messages.Select(Function(m) New ModelMessage With {
                                                            .Role = MapRole(m.Role),
                                                            .Content = m.ContentParts
                                                        })

        Dim request As New ModelRequest With {
                .Model = clientOptions.Model,
                .Stream = IsStream,
                .Messages = reqMessages
            }

        If generationOptions.Temperature IsNot Nothing Then request.Temperature = generationOptions.Temperature
        If generationOptions.TopP IsNot Nothing Then request.TopP = generationOptions.TopP
        If generationOptions.TopK IsNot Nothing Then request.TopK = generationOptions.TopK
        If generationOptions.Seed IsNot Nothing Then request.Seed = generationOptions.Seed
        If generationOptions.RepeatPenalty IsNot Nothing Then request.RepeatPenalty = generationOptions.RepeatPenalty
        If generationOptions.MaxTokens IsNot Nothing Then request.MaxTokens = generationOptions.MaxTokens

        Return request
    End Function

    ''' <summary>
    ''' Создание Http клиента для работы с LLM
    ''' </summary>
    ''' <param name="ClientOptions">Опции для подключения к LLM, название модели, базовый Url</param>
    ''' <param name="HttpClient">Если имеется альтернативный настроенный HttpClient, можно передать, иначе создаём экземпляр по-умолчанию</param>
    Public Sub New(ClientOptions As ChatClientOptions, Optional HttpClient As HttpClient = Nothing)
        Me.New(ClientOptions, New ChatGenerationOptions(), HttpClient)
    End Sub

    ''' <summary>
    ''' Создание Http клиента для работы с LLM
    ''' </summary>
    ''' <param name="ClientOptions">Опции для подключения к LLM, название модели, базовый Url</param>
    ''' <param name="GenerationOptions">Опции для настройки генерации ответа моделью</param>
    ''' <param name="HttpClient">Если имеется альтернативный настроенный HttpClient, можно передать, иначе создаём экземпляр по-умолчанию</param>
    Public Sub New(ClientOptions As ChatClientOptions, GenerationOptions As ChatGenerationOptions, Optional HttpClient As HttpClient = Nothing)
        Me.clientOptions = ClientOptions
        Me.generationOptions = GenerationOptions

        If HttpClient IsNot Nothing Then
            Me.http = HttpClient
            ownHttpClient = False
        Else
            Me.http = New HttpClient()
            ownHttpClient = True
        End If

        Me.http.BaseAddress = ClientOptions.BaseUrl
        Me.http.DefaultRequestHeaders.Authorization = New AuthenticationHeaderValue("Bearer", ClientOptions.ApiKey)
    End Sub

    ''' <summary>
    ''' Передача списка сообщений в LLM и получение ответа
    ''' </summary>
    ''' <param name="Messages">Коллекция сообщений. Минимум должно быть одно сообщение с запросом</param>
    ''' <param name="Ct">Токен отмены</param>
    ''' <returns>Объект ответа</returns>
    Public Async Function SendAsync(Messages As IEnumerable(Of ChatMessage), Optional Ct As CancellationToken = Nothing) As Task(Of ChatMessage)
        Dim reqModel = PrepareModelRequest(Messages, False)
        Dim reqJson = JsonSerializer.Serialize(reqModel, jsonOptions)
        Dim request As New HttpRequestMessage(HttpMethod.Post, "chat/completions") With {
            .Content = New StringContent(reqJson, Encoding.UTF8, "application/json")
        }

        Using response = Await http.SendAsync(request, Ct).ConfigureAwait(False)
            response.EnsureSuccessStatusCode()
            Dim responseJson = Await response.Content.ReadAsStringAsync(Ct).ConfigureAwait(False)

            Using jd = JsonDocument.Parse(responseJson)
                Dim content = jd.RootElement.GetProperty("choices")(0).
                                             GetProperty("message").
                                             GetProperty("content").
                                             GetString()

                Return New ChatMessage(ChatRole.Assistant, content)
            End Using
        End Using
    End Function

    Public Iterator Function SendStreamAsync(Messages As IEnumerable(Of ChatMessage), Optional Ct As CancellationToken = Nothing) As IEnumerable(Of ChatMessage)
        Dim reqModel = PrepareModelRequest(Messages, True)
        Dim reqJson = JsonSerializer.Serialize(reqModel, jsonOptions)
        Dim request As New HttpRequestMessage(HttpMethod.Post, "chat/completions") With {
            .Content = New StringContent(reqJson, Encoding.UTF8, "application/json")
        }

        Using response = http.Send(request, HttpCompletionOption.ResponseHeadersRead, Ct)
            response.EnsureSuccessStatusCode()

            Using stream = response.Content.ReadAsStream(Ct)
                Using reader As New StreamReader(stream)

                    ' Основные параметры сообщения
                    Dim msgId = Guid.NewGuid()
                    Dim msgTimestamp As Date = Date.UtcNow
                    Dim fragmentIndex As Integer = -1

                    While Not reader.EndOfStream
                        Ct.ThrowIfCancellationRequested()

                        Dim line = reader.ReadLine()

                        If String.IsNullOrWhiteSpace(line) Then Continue While
                        If Not line.StartsWith("data: ") Then Continue While
                        If line = "data: [DONE]" Then Exit While

                        Dim jsonPart = line.Substring(6)

                        Using doc = JsonDocument.Parse(jsonPart)
                            Dim root = doc.RootElement
                            Dim choice = root.GetProperty("choices")(0)
                            Dim delta = choice.GetProperty("delta")
                            Dim content As String = Nothing

                            If delta.TryGetProperty("content", Nothing) Then
                                content = delta.GetProperty("content").GetString()
                                If String.IsNullOrEmpty(content) Then Continue While
                            End If

                            fragmentIndex += 1

                            Dim message As New ChatMessage(msgId, msgTimestamp, ChatRole.Assistant, If(content, String.Empty))
                            message.Metadata.FragmentIndex = fragmentIndex

                            ' Finish reason
                            If choice.TryGetProperty("finish_reason", Nothing) Then
                                message.Metadata.FinishReason = choice.GetProperty("finish_reason").GetString()
                            End If

                            ' Model
                            If root.TryGetProperty("model", Nothing) Then
                                message.Metadata.Model = root.GetProperty("model").GetString()
                            End If

                            ' Request ID
                            If root.TryGetProperty("id", Nothing) Then
                                message.Metadata.RequestId = root.GetProperty("id").GetString()
                            End If

                            ' Timings
                            If root.TryGetProperty("timings", Nothing) Then
                                Dim timings = root.GetProperty("timings")

                                If timings.TryGetProperty("prompt_n", Nothing) Then
                                    message.Metadata.PromptTokenCount = timings.GetProperty("prompt_n").GetInt32()
                                End If

                                If timings.TryGetProperty("predicted_n", Nothing) Then
                                    message.Metadata.CompletionTokenCount = timings.GetProperty("predicted_n").GetInt32()
                                End If

                                If timings.TryGetProperty("prompt_ms", Nothing) Then
                                    message.Metadata.PromptDurationMs = timings.GetProperty("prompt_ms").GetDouble()
                                End If

                                If timings.TryGetProperty("predicted_ms", Nothing) Then
                                    message.Metadata.CompletionDurationMs = timings.GetProperty("predicted_ms").GetDouble()
                                End If

                                If timings.TryGetProperty("prompt_per_second", Nothing) Then
                                    message.Metadata.PromptTokensPerSecond = timings.GetProperty("prompt_per_second").GetDouble()
                                End If

                                If timings.TryGetProperty("predicted_per_second", Nothing) Then
                                    message.Metadata.CompletionTokensPerSecond = timings.GetProperty("predicted_per_second").GetDouble()
                                End If
                            End If

                            Yield message
                        End Using
                    End While

                End Using
            End Using
        End Using
    End Function

    Public Sub Dispose() Implements IDisposable.Dispose
        If ownHttpClient Then http.Dispose()
    End Sub

End Class