Imports POS.Application.Services
Imports POS.Infrastructure.Data
Imports POS.Infrastructure.Services
Imports System.IO
Imports System.Text.Json

Friend Module Program

    <STAThread()>
    Friend Sub Main(args As String())
        System.Windows.Forms.Application.SetHighDpiMode(HighDpiMode.SystemAware)
        System.Windows.Forms.Application.EnableVisualStyles()
        System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(False)

        Dim connectionString = ResolveConnectionString()

        Dim initializer = New SchemaInitializer(connectionString)
        initializer.EnsureCreated()

        Dim repository = New SqlServerSalesRepository(connectionString)
        Dim folioGenerator = New TimestampFolioGenerator()
        Dim service = New SalesService(repository, folioGenerator)

        System.Windows.Forms.Application.Run(New FrmListadoVentas(service))
    End Sub

    Private Function ResolveConnectionString() As String
        Dim fromEnv = Environment.GetEnvironmentVariable("POS_SQLSERVER_CONNECTION")
        If Not String.IsNullOrWhiteSpace(fromEnv) Then
            Return fromEnv
        End If

        Dim configPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json")
        If Not File.Exists(configPath) Then
            Throw New InvalidOperationException("No se encontro appsettings.json ni POS_SQLSERVER_CONNECTION.")
        End If

        Dim json = File.ReadAllText(configPath)
        Using doc = JsonDocument.Parse(json)
            Dim root = doc.RootElement
            Dim connSection As JsonElement
            If Not root.TryGetProperty("ConnectionStrings", connSection) Then
                Throw New InvalidOperationException("No existe la seccion ConnectionStrings en appsettings.json.")
            End If

            Dim defaultConn As JsonElement
            If connSection.TryGetProperty("DefaultConnection", defaultConn) Then
                Dim value = defaultConn.GetString()
                If Not String.IsNullOrWhiteSpace(value) Then
                    Return value
                End If
            End If
        End Using

        Throw New InvalidOperationException("ConnectionStrings:DefaultConnection no esta configurada.")
    End Function
End Module
