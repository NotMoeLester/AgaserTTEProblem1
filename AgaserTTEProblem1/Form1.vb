Imports MySql.Data.MySqlClient

Public Class Form1
    Dim conn As MySqlConnection
    Dim COMMAND As MySqlCommand

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Condition.SelectedIndex = 1
    End Sub

    Private Sub saveArtifact_Click(sender As Object, e As EventArgs) Handles saveArtifact.Click
        Dim query As String = "INSERT INTO `artifacts_tbl` (artifact_name, country, year_found, `condition`, is_deleted) VALUES (@artifact_name, @country, @year_found, @condition, '0')"

        Try
            Using conn As New MySqlConnection("server=localhost; userid=root; password=root; database=museum_db")
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)

                    If Not String.IsNullOrWhiteSpace(artifactName.Text) And
                       Not String.IsNullOrWhiteSpace(originCountry.Text) And
                       Not String.IsNullOrWhiteSpace(year_Discovered.Text) Then

                        Dim YearDiscovered As Integer

                        If Not Integer.TryParse(Me.year_Discovered.Text, YearDiscovered) Then
                            MessageBox.Show("Year must be a number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            Exit Sub
                        End If

                        If YearDiscovered <= 0 Then
                            MessageBox.Show("year must be greater than zero", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            Exit Sub
                        End If

                        cmd.Parameters.AddWithValue("@artifact_name", artifactName.Text)
                        cmd.Parameters.AddWithValue("@country", originCountry.Text)
                        cmd.Parameters.AddWithValue("@year_found", YearDiscovered)
                        cmd.Parameters.AddWithValue("@condition", Condition.Text)

                        cmd.ExecuteNonQuery()
                        MessageBox.Show("Record Inserted Beautifully", "Added Information", MessageBoxButtons.OK, MessageBoxIcon.Information)

                        artifactName.Clear()
                        originCountry.Clear()
                        year_Discovered.Clear()
                        RefreshGrid()

                    Else
                        MessageBox.Show("Please Fill out all Fields", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub RefreshGrid()
        Dim baseQuery As String = "SELECT id, artifact_name, country, year_found, `condition` FROM `artifacts_tbl` WHERE is_Deleted='0'"

        Dim query As String = baseQuery

        Using conn As New MySqlConnection("server=localhost; userid=root; password=root; database=museum_db")
            Dim adapter As New MySqlDataAdapter(query, conn)
            Dim table As New DataTable()
            adapter.Fill(table)
            DataGridView1.DataSource = table

            If DataGridView1.Columns.Contains("id") Then
                DataGridView1.Columns("id").Visible = False
            End If
        End Using
    End Sub

    Private Sub loadRecords_Click(sender As Object, e As EventArgs) Handles loadRecords.Click
        Dim query As String = "SELECT id, artifact_name, country, year_found, `condition` FROM `artifacts_tbl` WHERE is_Deleted='0'"

        Try
            Using conn As New MySqlConnection("server=localhost; userid=root; password=root; database=museum_db")
                Dim adapter As New MySqlDataAdapter(query, conn)
                Dim table As New DataTable()

                adapter.Fill(table)
                DataGridView1.DataSource = table

                If DataGridView1.Columns.Contains("id") Then
                    DataGridView1.Columns("id").Visible = False
                End If

                artifactName.Clear()
                originCountry.Clear()
                year_Discovered.Clear()
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub updateArtifact_Click(sender As Object, e As EventArgs) Handles updateArtifact.Click
        If String.IsNullOrWhiteSpace(TextBoxHiddenID.Text) Then
            MessageBox.Show("Select a record first")
            Return
        End If

        Dim YearDiscovered As Integer
        If Not Integer.TryParse(year_Discovered.Text, YearDiscovered) Then
            MessageBox.Show("Year must be a number")
            Return
        End If

        Dim query As String = "UPDATE `artifacts_tbl` SET artifact_name = @artifact_name, country = @country, year_found = @year_found, `condition` = @condition WHERE id = @id"

        Try
            Using conn As New MySqlConnection("server=localhost; userid=root; password=root; database=museum_db")
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", CInt(TextBoxHiddenID.Text))
                    cmd.Parameters.AddWithValue("@artifact_name", artifactName.Text)
                    cmd.Parameters.AddWithValue("@country", originCountry.Text)
                    cmd.Parameters.AddWithValue("@year_found", YearDiscovered)
                    cmd.Parameters.AddWithValue("@condition", Condition.Text)

                    cmd.ExecuteNonQuery()
                    RefreshGrid()
                    MessageBox.Show("Record Updated")
                End Using
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub deleteArtifact_Click(sender As Object, e As EventArgs) Handles deleteArtifact.Click
        If DataGridView1.CurrentRow Is Nothing Then
            MessageBox.Show("Select a row to delete", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim selectedID As Integer = CInt(DataGridView1.CurrentRow.Cells("id").Value)

        Dim confirm As DialogResult = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If confirm <> DialogResult.Yes Then
            Return
        End If

        Dim query As String = "UPDATE `artifacts_tbl` SET is_deleted='1' WHERE id=@id"
        Try
            Using conn As New MySqlConnection("server=localhost; userid=root; password=root; database=museum_db")
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", selectedID)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Record deleted", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information)

            RefreshGrid()
            artifactName.Clear()
            originCountry.Clear()
            year_Discovered.Clear()
            TextBoxHiddenID.Clear()

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        If e.RowIndex < 0 Then
            Return
        End If

        Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)

        artifactName.Text = row.Cells("artifact_name").Value.ToString()
        originCountry.Text = row.Cells("country").Value.ToString()
        year_Discovered.Text = row.Cells("year_found").Value.ToString()
        Condition.Text = row.Cells("condition").Value.ToString()
        TextBoxHiddenID.Text = row.Cells("id").Value.ToString()
    End Sub

End Class
