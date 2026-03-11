<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'UI Components
    Friend WithEvents lblTitle As Label
    Friend WithEvents pbThemeToggle As PictureBox
    Friend WithEvents pbUpload As PictureBox
    Friend WithEvents pbDetected As PictureBox
    Friend WithEvents btnUpload As Button
    Friend WithEvents btnDetect As Button
    Friend WithEvents dgvObjects As DataGridView
    Friend WithEvents TableLayoutPanelMain As TableLayoutPanel
    Friend WithEvents lblStatus As Label

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.pbThemeToggle = New System.Windows.Forms.PictureBox()
        Me.TableLayoutPanelMain = New System.Windows.Forms.TableLayoutPanel()
        Me.pbUpload = New System.Windows.Forms.PictureBox()
        Me.pbDetected = New System.Windows.Forms.PictureBox()
        Me.btnUpload = New System.Windows.Forms.Button()
        Me.btnDetect = New System.Windows.Forms.Button()
        Me.dgvObjects = New System.Windows.Forms.DataGridView()
        Me.lblStatus = New System.Windows.Forms.Label()
        CType(Me.pbThemeToggle, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pbUpload, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pbDetected, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvObjects, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblTitle
        '
        Me.lblTitle.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblTitle.Location = New System.Drawing.Point(20, 10)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(700, 40)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "Image Object Detection"
        Me.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pbThemeToggle
        '
        Me.pbThemeToggle.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pbThemeToggle.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pbThemeToggle.Location = New System.Drawing.Point(740, 15)
        Me.pbThemeToggle.Name = "pbThemeToggle"
        Me.pbThemeToggle.Size = New System.Drawing.Size(32, 32)
        Me.pbThemeToggle.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pbThemeToggle.TabIndex = 1
        Me.pbThemeToggle.TabStop = False
        '
        'TableLayoutPanelMain
        '
        Me.TableLayoutPanelMain.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TableLayoutPanelMain.ColumnCount = 2
        Me.TableLayoutPanelMain.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanelMain.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanelMain.RowCount = 1
        Me.TableLayoutPanelMain.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanelMain.Controls.Add(Me.pbUpload, 0, 0)
        Me.TableLayoutPanelMain.Controls.Add(Me.pbDetected, 1, 0)
        Me.TableLayoutPanelMain.Location = New System.Drawing.Point(20, 60)
        Me.TableLayoutPanelMain.Name = "TableLayoutPanelMain"
        Me.TableLayoutPanelMain.Size = New System.Drawing.Size(760, 400)
        Me.TableLayoutPanelMain.TabIndex = 2
        '
        'pbUpload
        '
        Me.pbUpload.BackColor = System.Drawing.Color.LightGray
        Me.pbUpload.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pbUpload.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pbUpload.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pbUpload.TabIndex = 0
        Me.pbUpload.TabStop = False
        '
        'pbDetected
        '
        Me.pbDetected.BackColor = System.Drawing.Color.LightGray
        Me.pbDetected.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pbDetected.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pbDetected.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pbDetected.TabIndex = 1
        Me.pbDetected.TabStop = False
        '
        'btnUpload
        '
        Me.btnUpload.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnUpload.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.btnUpload.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnUpload.Location = New System.Drawing.Point(220, 470)
        Me.btnUpload.Name = "btnUpload"
        Me.btnUpload.Size = New System.Drawing.Size(120, 40)
        Me.btnUpload.TabIndex = 4
        Me.btnUpload.Text = "  Upload"
        Me.btnUpload.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnUpload.UseVisualStyleBackColor = True
        '
        'btnDetect
        '
        Me.btnDetect.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnDetect.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.btnDetect.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnDetect.Location = New System.Drawing.Point(460, 470)
        Me.btnDetect.Name = "btnDetect"
        Me.btnDetect.Size = New System.Drawing.Size(120, 40)
        Me.btnDetect.TabIndex = 5
        Me.btnDetect.Text = "  Detect"
        Me.btnDetect.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnDetect.UseVisualStyleBackColor = True
        '
        'dgvObjects
        '
        Me.dgvObjects.Anchor = CType((((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right)), System.Windows.Forms.AnchorStyles)
        Me.dgvObjects.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvObjects.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {
            New System.Windows.Forms.DataGridViewTextBoxColumn() With {.HeaderText = "Object Name", .Name = "colObjectName", .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill},
            New System.Windows.Forms.DataGridViewTextBoxColumn() With {.HeaderText = "Count", .Name = "colCount", .Width = 80}
        })
        Me.dgvObjects.Location = New System.Drawing.Point(20, 530)
        Me.dgvObjects.Name = "dgvObjects"
        Me.dgvObjects.RowTemplate.Height = 25
        Me.dgvObjects.Size = New System.Drawing.Size(760, 120)
        Me.dgvObjects.TabIndex = 6
        '
        'lblStatus
        '
        Me.lblStatus.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblStatus.Location = New System.Drawing.Point(20, 660)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(760, 20)
        Me.lblStatus.TabIndex = 7
        Me.lblStatus.Text = "Ready"
        Me.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(790, 685)
        Me.MinimumSize = New System.Drawing.Size(790, 685)
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.pbThemeToggle)
        Me.Controls.Add(Me.TableLayoutPanelMain)
        Me.Controls.Add(Me.btnUpload)
        Me.Controls.Add(Me.btnDetect)
        Me.Controls.Add(Me.dgvObjects)
        Me.Controls.Add(Me.lblStatus)
        Me.Name = "Form1"
        Me.Text = "Image Object Detection"
        CType(Me.pbThemeToggle, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pbUpload, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pbDetected, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvObjects, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

End Class