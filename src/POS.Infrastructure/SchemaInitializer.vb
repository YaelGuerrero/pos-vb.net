Imports Microsoft.Data.SqlClient

Namespace Data
    Public Class SchemaInitializer
        Private ReadOnly _connectionString As String

        Public Sub New(connectionString As String)
            _connectionString = connectionString
        End Sub

        Public Sub EnsureCreated()
            EnsureDatabaseExists()

            Using connection = New SqlConnection(_connectionString)
                Using command = New SqlCommand(GetSchemaSql(), connection)
                    connection.Open()
                    command.ExecuteNonQuery()
                End Using
            End Using
        End Sub

        Private Sub EnsureDatabaseExists()
            Dim builder = New SqlConnectionStringBuilder(_connectionString)
            Dim databaseName = builder.InitialCatalog
            If String.IsNullOrWhiteSpace(databaseName) Then
                Throw New InvalidOperationException("La cadena de conexion debe incluir Database o Initial Catalog.")
            End If

            Dim masterBuilder = New SqlConnectionStringBuilder(_connectionString) With {
                .InitialCatalog = "master"
            }

            Using connection = New SqlConnection(masterBuilder.ConnectionString)
                connection.Open()
                Using command = New SqlCommand("
IF DB_ID(@DatabaseName) IS NULL
BEGIN
    DECLARE @sql NVARCHAR(MAX) = N'CREATE DATABASE [' + REPLACE(@DatabaseName, ']', ']]') + N']';
    EXEC(@sql);
END;", connection)
                    command.Parameters.AddWithValue("@DatabaseName", databaseName)
                    command.ExecuteNonQuery()
                End Using
            End Using
        End Sub

        Private Shared Function GetSchemaSql() As String
            Return "
IF OBJECT_ID('Sales', 'U') IS NULL
BEGIN
    CREATE TABLE Sales(
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Folio NVARCHAR(50) NOT NULL,
        Fecha DATETIME2 NOT NULL,
        CashierId INT NOT NULL,
        Subtotal DECIMAL(18,2) NOT NULL,
        Tax DECIMAL(18,2) NOT NULL,
        Total DECIMAL(18,2) NOT NULL,
        Estado INT NOT NULL,
        AnuladaMotivo NVARCHAR(250) NULL,
        AnuladaPor INT NULL,
        AnuladaEn DATETIME2 NULL
    );

    CREATE INDEX IX_Sales_Fecha ON Sales(Fecha);
    CREATE INDEX IX_Sales_Folio ON Sales(Folio);
END;

IF OBJECT_ID('SaleItems', 'U') IS NULL
BEGIN
    CREATE TABLE SaleItems(
        Id INT IDENTITY(1,1) PRIMARY KEY,
        SaleId INT NOT NULL FOREIGN KEY REFERENCES Sales(Id),
        ProductId INT NOT NULL,
        Description NVARCHAR(200) NOT NULL,
        Qty DECIMAL(18,2) NOT NULL,
        UnitPrice DECIMAL(18,2) NOT NULL,
        Discount DECIMAL(18,2) NOT NULL,
        LineTotal DECIMAL(18,2) NOT NULL
    );

    CREATE INDEX IX_SaleItems_SaleId ON SaleItems(SaleId);
END;

IF OBJECT_ID('Payments', 'U') IS NULL
BEGIN
    CREATE TABLE Payments(
        Id INT IDENTITY(1,1) PRIMARY KEY,
        SaleId INT NOT NULL FOREIGN KEY REFERENCES Sales(Id),
        Method NVARCHAR(50) NOT NULL,
        Amount DECIMAL(18,2) NOT NULL,
        Reference NVARCHAR(120) NULL,
        PaidAt DATETIME2 NOT NULL
    );
END;"
        End Function
    End Class
End Namespace
