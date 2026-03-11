Imports System.Drawing
Imports Microsoft.Win32
Imports System.Net.Http
Imports System.Threading.Tasks
Imports System.IO
Imports Newtonsoft.Json
Imports System.Windows.Forms

Public Class Form1
    Private isDarkTheme As Boolean = False
    Private httpClient As New HttpClient()
    Private currentImagePath As String = ""
    Private zoomFactor As Double = 1.0
    Private originalProcessedImage As Image = Nothing

    ' API Response Classes
    Private Class DetectionResult
        Public Property counts As Dictionary(Of String, Integer)
        Public Property images As ImageData
        Public Property status As String
        Public Property processing_time As Double
        Public Property message As String
        Public Property total_objects As Integer
    End Class

    Private Class ImageData
        Public Property original As ImageInfo
        Public Property processed As ImageInfo
    End Class

    Private Class ImageInfo
        Public Property url As String
        Public Property base64 As String
    End Class

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Set form to default size and position
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Size = New Size(790, 685)
        Me.MinimumSize = New Size(790, 685)

        ' Always use dark theme by default
        isDarkTheme = True

        ApplyTheme()

        ' Remove zoom buttons if present (designer or code)
        For Each ctrl As Control In Me.Controls.OfType(Of Button)().ToList()
            If ctrl.Name = "btnZoomIn" OrElse ctrl.Name = "btnZoomOut" Then
                Me.Controls.Remove(ctrl)
                ctrl.Dispose()
            End If
        Next

        ' Add handler for pbDetected click to show modal
        AddHandler pbDetected.Click, AddressOf pbDetected_Click
    End Sub

    Private Sub pbThemeToggle_Click(sender As Object, e As EventArgs) Handles pbThemeToggle.Click
        isDarkTheme = Not isDarkTheme
        ApplyTheme()
    End Sub

    Private Sub btnUpload_Click(sender As Object, e As EventArgs) Handles btnUpload.Click
        Using ofd As New OpenFileDialog()
            ofd.Title = "Select an Image"
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif"
            ofd.RestoreDirectory = True

            If ofd.ShowDialog() = DialogResult.OK Then
                Try
                    ' Dispose previous image to avoid memory leak
                    If pbUpload.Image IsNot Nothing Then
                        pbUpload.Image.Dispose()
                    End If
                    pbUpload.Image = Image.FromFile(ofd.FileName)
                    currentImagePath = ofd.FileName
                    lblStatus.Text = "Image loaded successfully"
                Catch ex As Exception
                    MessageBox.Show("Failed to load image: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    lblStatus.Text = "Error loading image"
                End Try
            End If
        End Using
    End Sub

    Private Async Sub btnDetect_Click(sender As Object, e As EventArgs) Handles btnDetect.Click
        If String.IsNullOrEmpty(currentImagePath) Then
            MessageBox.Show("Please upload an image first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            btnDetect.Enabled = False
            btnDetect.Text = "Detecting..."
            lblStatus.Text = "Processing image..."

            ' Create multipart form data
            Using formData As New MultipartFormDataContent()
                ' Read the image file
                Dim imageBytes As Byte() = File.ReadAllBytes(currentImagePath)
                Dim imageContent As New ByteArrayContent(imageBytes)
                formData.Add(imageContent, "image", Path.GetFileName(currentImagePath))

                ' Send POST request to the API
                Dim response As HttpResponseMessage = Await httpClient.PostAsync("http://localhost:5000/api/detect", formData)

                If response.IsSuccessStatusCode Then
                    ' Get the response data
                    Dim responseData As String = Await response.Content.ReadAsStringAsync()
                    Dim result As DetectionResult = JsonConvert.DeserializeObject(Of DetectionResult)(responseData)

                    ' Update status
                    lblStatus.Text = result.message

                    ' Update the DataGridView with detection results
                    dgvObjects.Rows.Clear()
                    For Each kvp In result.counts
                        dgvObjects.Rows.Add(kvp.Key, kvp.Value)
                    Next

                    ' Display the processed image using base64 data
                    Try
                        If pbDetected.Image IsNot Nothing Then
                            pbDetected.Image.Dispose()
                        End If

                        ' Convert base64 to image
                        Dim processedImageBytes As Byte() = Convert.FromBase64String(result.images.processed.base64)
                        Using ms As New MemoryStream(processedImageBytes)
                            If originalProcessedImage IsNot Nothing Then
                                originalProcessedImage.Dispose()
                            End If
                            originalProcessedImage = Image.FromStream(ms)
                            zoomFactor = 1.0
                            ShowZoomedImage()
                        End Using

                        lblStatus.Text = $"Detection completed in {result.processing_time} seconds. Total objects: {result.total_objects}"
                    Catch ex As Exception
                        lblStatus.Text = "Failed to load processed image."
                        MessageBox.Show("The processed image could not be loaded: " & ex.Message, "Image Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End Try
                Else
                    Dim errorResponse As String = Await response.Content.ReadAsStringAsync()
                    Dim errorResult As DetectionResult = JsonConvert.DeserializeObject(Of DetectionResult)(errorResponse)
                    lblStatus.Text = errorResult.message
                    MessageBox.Show(errorResult.message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End Using
        Catch ex As Exception
            lblStatus.Text = $"Error: {ex.Message}"
            MessageBox.Show($"Error during detection: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            btnDetect.Enabled = True
            btnDetect.Text = "Detect"
        End Try
    End Sub

    Private Sub ApplyTheme()
        If isDarkTheme Then
            Me.BackColor = Color.FromArgb(32, 32, 32)
            lblTitle.ForeColor = Color.White
            lblTitle.BackColor = Color.FromArgb(32, 32, 32)
            pbUpload.BackColor = Color.FromArgb(48, 48, 48)
            pbDetected.BackColor = Color.FromArgb(48, 48, 48)
            btnUpload.BackColor = Color.FromArgb(64, 64, 64)
            btnUpload.ForeColor = Color.White
            btnDetect.BackColor = Color.FromArgb(64, 64, 64)
            btnDetect.ForeColor = Color.White
            dgvObjects.BackgroundColor = Color.FromArgb(32, 32, 32)
            dgvObjects.DefaultCellStyle.BackColor = Color.FromArgb(48, 48, 48)
            dgvObjects.DefaultCellStyle.ForeColor = Color.White
            dgvObjects.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(32, 32, 32)
            dgvObjects.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
            pbThemeToggle.Image = DrawSunIcon(pbThemeToggle.Width, pbThemeToggle.Height)
            dgvObjects.EnableHeadersVisualStyles = False
            dgvObjects.GridColor = Color.FromArgb(64, 64, 64)
            dgvObjects.DefaultCellStyle.SelectionBackColor = Color.FromArgb(80, 80, 120)
            dgvObjects.DefaultCellStyle.SelectionForeColor = Color.White
            dgvObjects.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 11, FontStyle.Bold)
            dgvObjects.DefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Regular)
            dgvObjects.RowHeadersVisible = False
            dgvObjects.BorderStyle = BorderStyle.None
            lblStatus.ForeColor = Color.White
            lblStatus.BackColor = Color.FromArgb(32, 32, 32)
        Else
            Me.BackColor = Color.White
            lblTitle.ForeColor = Color.Black
            lblTitle.BackColor = Color.White
            pbUpload.BackColor = Color.LightGray
            pbDetected.BackColor = Color.LightGray
            btnUpload.BackColor = Color.WhiteSmoke
            btnUpload.ForeColor = Color.Black
            btnDetect.BackColor = Color.WhiteSmoke
            btnDetect.ForeColor = Color.Black
            dgvObjects.BackgroundColor = Color.White
            dgvObjects.DefaultCellStyle.BackColor = Color.White
            dgvObjects.DefaultCellStyle.ForeColor = Color.Black
            dgvObjects.ColumnHeadersDefaultCellStyle.BackColor = Color.Gainsboro
            dgvObjects.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black
            pbThemeToggle.Image = DrawMoonIcon(pbThemeToggle.Width, pbThemeToggle.Height)
            dgvObjects.EnableHeadersVisualStyles = False
            dgvObjects.GridColor = Color.Gainsboro
            dgvObjects.DefaultCellStyle.SelectionBackColor = Color.LightSkyBlue
            dgvObjects.DefaultCellStyle.SelectionForeColor = Color.Black
            dgvObjects.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 11, FontStyle.Bold)
            dgvObjects.DefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Regular)
            dgvObjects.RowHeadersVisible = False
            dgvObjects.BorderStyle = BorderStyle.None
            lblStatus.ForeColor = Color.Black
            lblStatus.BackColor = Color.White
        End If
    End Sub

    Private Function DrawSunIcon(width As Integer, height As Integer) As Image
        Dim bmp As New Bitmap(width, height)
        Using g As Graphics = Graphics.FromImage(bmp)
            g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
            Dim center As New PointF(width / 2, height / 2)
            Dim radius As Single = Math.Min(width, height) / 4
            ' Draw sun core
            g.FillEllipse(Brushes.Gold, center.X - radius, center.Y - radius, radius * 2, radius * 2)
            ' Draw rays
            For i As Integer = 0 To 7
                Dim angle As Double = i * Math.PI / 4
                Dim x1 = center.X + Math.Cos(angle) * (radius + 2)
                Dim y1 = center.Y + Math.Sin(angle) * (radius + 2)
                Dim x2 = center.X + Math.Cos(angle) * (radius + 10)
                Dim y2 = center.Y + Math.Sin(angle) * (radius + 10)
                g.DrawLine(New Pen(Color.Gold, 2), CSng(x1), CSng(y1), CSng(x2), CSng(y2))
            Next
        End Using
        Return bmp
    End Function

    Private Function DrawMoonIcon(width As Integer, height As Integer) As Image
        Dim bmp As New Bitmap(width, height)
        Using g As Graphics = Graphics.FromImage(bmp)
            g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
            Dim center As New PointF(width / 2, height / 2)
            Dim radius As Single = Math.Min(width, height) / 3
            ' Draw main moon
            g.FillEllipse(Brushes.LightGray, center.X - radius, center.Y - radius, radius * 2, radius * 2)
            ' Draw cutout for crescent
            g.FillEllipse(New SolidBrush(Me.BackColor), center.X - radius / 2, center.Y - radius, radius * 2, radius * 2)
        End Using
        Return bmp
    End Function

    Private Function IsSystemInDarkMode() As Boolean
        Try
            Using key = Registry.CurrentUser.OpenSubKey("Software\Microsoft\Windows\CurrentVersion\Themes\Personalize")
                If key IsNot Nothing Then
                    Dim value = key.GetValue("AppsUseLightTheme")
                    If value IsNot Nothing AndAlso Convert.ToInt32(value) = 0 Then
                        Return True ' Dark mode
                    End If
                End If
            End Using
        Catch
            ' Ignore and fallback to default
        End Try
        Return False ' Default to light mode
    End Function

    Private Sub ShowZoomedImage()
        If originalProcessedImage Is Nothing Then Return

        Dim newWidth As Integer = CInt(originalProcessedImage.Width * zoomFactor)
        Dim newHeight As Integer = CInt(originalProcessedImage.Height * zoomFactor)
        Dim bmp As New Bitmap(newWidth, newHeight)
        Using g As Graphics = Graphics.FromImage(bmp)
            g.InterpolationMode = Drawing2D.InterpolationMode.HighQualityBicubic
            g.DrawImage(originalProcessedImage, 0, 0, newWidth, newHeight)
        End Using

        If pbDetected.Image IsNot Nothing Then
            pbDetected.Image.Dispose()
        End If
        pbDetected.Image = bmp
        pbDetected.SizeMode = PictureBoxSizeMode.Zoom
    End Sub

    Private Sub pbDetected_Click(sender As Object, e As EventArgs)
        If originalProcessedImage Is Nothing Then Return

        Dim modal As New ZoomImageForm(originalProcessedImage)
        modal.ShowDialog(Me)
    End Sub
End Class

' Modal form for zooming and panning image with mouse scroll and drag
Public Class ZoomImageForm
    Inherits Form

    Private pictureBox As New PictureBox()
    Private zoomFactor As Double = 1.0
    Private originalImage As Image
    Private imageOffset As Point = Point.Empty
    Private isDragging As Boolean = False
    Private dragStartPoint As Point

    Public Sub New(img As Image)
        Me.Text = "Zoom Image"
        Me.Size = New Size(900, 700)
        Me.StartPosition = FormStartPosition.CenterParent
        Me.FormBorderStyle = FormBorderStyle.Sizable
        Me.MinimizeBox = False
        Me.MaximizeBox = True

        originalImage = CType(img.Clone(), Image)

        pictureBox.Dock = DockStyle.Fill
        pictureBox.SizeMode = PictureBoxSizeMode.CenterImage
        pictureBox.Image = New Bitmap(originalImage)
        pictureBox.BackColor = Color.Black
        pictureBox.Cursor = Cursors.Hand
        Me.Controls.Add(pictureBox)

        AddHandler pictureBox.MouseWheel, AddressOf PictureBox_MouseWheel
        AddHandler Me.MouseWheel, AddressOf PictureBox_MouseWheel
        AddHandler pictureBox.MouseDown, AddressOf PictureBox_MouseDown
        AddHandler pictureBox.MouseMove, AddressOf PictureBox_MouseMove
        AddHandler pictureBox.MouseUp, AddressOf PictureBox_MouseUp

        pictureBox.Focus()
        pictureBox.TabStop = True
    End Sub

    Protected Overrides Sub OnShown(e As EventArgs)
        MyBase.OnShown(e)
        pictureBox.Focus()
    End Sub

    Private Sub PictureBox_MouseWheel(sender As Object, e As MouseEventArgs)
        Dim oldZoom = zoomFactor
        If e.Delta > 0 Then
            zoomFactor += 0.1
            If zoomFactor > 5.0 Then zoomFactor = 5.0
        Else
            zoomFactor -= 0.1
            If zoomFactor < 0.1 Then zoomFactor = 0.1
        End If
        ' Adjust offset to keep the image centered on the mouse position
        If zoomFactor <> oldZoom Then
            Dim mousePos = pictureBox.PointToClient(Cursor.Position)
            Dim relX = (mousePos.X - imageOffset.X) / oldZoom
            Dim relY = (mousePos.Y - imageOffset.Y) / oldZoom
            imageOffset.X = CInt(mousePos.X - relX * zoomFactor)
            imageOffset.Y = CInt(mousePos.Y - relY * zoomFactor)
        End If
        ShowZoomedImage()
    End Sub

    Private Sub PictureBox_MouseDown(sender As Object, e As MouseEventArgs)
        If e.Button = MouseButtons.Left Then
            isDragging = True
            dragStartPoint = e.Location
            pictureBox.Cursor = Cursors.SizeAll
        End If
    End Sub

    Private Sub PictureBox_MouseMove(sender As Object, e As MouseEventArgs)
        If isDragging Then
            Dim dx = e.X - dragStartPoint.X
            Dim dy = e.Y - dragStartPoint.Y
            imageOffset.X += dx
            imageOffset.Y += dy
            dragStartPoint = e.Location
            ShowZoomedImage()
        End If
    End Sub

    Private Sub PictureBox_MouseUp(sender As Object, e As MouseEventArgs)
        If e.Button = MouseButtons.Left Then
            isDragging = False
            pictureBox.Cursor = Cursors.Hand
        End If
    End Sub

    Private Sub ShowZoomedImage()
        If originalImage Is Nothing Then Return

        Dim newWidth As Integer = CInt(originalImage.Width * zoomFactor)
        Dim newHeight As Integer = CInt(originalImage.Height * zoomFactor)
        Dim bmp As New Bitmap(pictureBox.Width, pictureBox.Height)
        Using g As Graphics = Graphics.FromImage(bmp)
            g.Clear(Color.Black)
            g.InterpolationMode = Drawing2D.InterpolationMode.HighQualityBicubic
            g.DrawImage(originalImage, imageOffset.X, imageOffset.Y, newWidth, newHeight)
        End Using

        If pictureBox.Image IsNot Nothing Then
            pictureBox.Image.Dispose()
        End If
        pictureBox.Image = bmp
        pictureBox.SizeMode = PictureBoxSizeMode.Normal
    End Sub

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        ShowZoomedImage()
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then
            If originalImage IsNot Nothing Then
                originalImage.Dispose()
                originalImage = Nothing
            End If
            If pictureBox.Image IsNot Nothing Then
                pictureBox.Image.Dispose()
            End If
        End If
        MyBase.Dispose(disposing)
    End Sub
End Class