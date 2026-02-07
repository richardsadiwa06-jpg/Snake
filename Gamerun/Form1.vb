Public Class Form1

    'GAME VARIABLES
    Dim snake As New List(Of Point)
    Dim food As Point
    Dim direction As String = "Right"
    Dim blockSize As Integer = 20
    Dim rand As New Random()
    Dim score As Integer = 0
    Dim gameRunning As Boolean = False
    Dim showTryAgain As Boolean = False
    Dim showInstructions As Boolean = True
    Dim wallThickness As Integer = 20
    Dim gameSpeed As Integer = 100

    ' FORM LOAD
    Protected Overrides Sub OnLoad(e As EventArgs)
        MyBase.OnLoad(e)

        Me.Width = 600
        Me.Height = 400
        Me.KeyPreview = True
        Me.DoubleBuffered = True
        Me.BackColor = Color.Black

        Timer1.Stop()

        lblScore.Text = "Score: 0"
        btnStart.Visible = True
        cmbDifficulty.Visible = True

        cmbDifficulty.Items.Clear()
        cmbDifficulty.Items.Add("Easy")
        cmbDifficulty.Items.Add("Medium")
        cmbDifficulty.Items.Add("Hard")
        cmbDifficulty.SelectedIndex = 1
        cmbDifficulty.DropDownStyle = ComboBoxStyle.DropDownList
    End Sub

    ' START BUTTON
    Private Sub btnStart_Click(sender As Object, e As EventArgs) Handles btnStart.Click

        Select Case cmbDifficulty.SelectedItem.ToString()
            Case "Easy" : gameSpeed = 150
            Case "Medium" : gameSpeed = 100
            Case "Hard" : gameSpeed = 50
        End Select

        MessageBox.Show(" GAME MECHANICS:
Snake Game control by using arrow key up,down,left,right
Eat food to grow
Avoid walls and yourself
Choose Diffuculty before you start")

        btnStart.Visible = False
        cmbDifficulty.Visible = False

        snake.Clear()
        snake.Add(New Point(100, 100))
        snake.Add(New Point(80, 100))

        direction = "Right"
        score = 0
        gameRunning = True
        showTryAgain = False
        showInstructions = False
        lblScore.Text = "Score: 0"

        Timer1.Interval = gameSpeed
        CreateFood()
        Timer1.Start()
        Me.Invalidate()
    End Sub

    ' FOOD
    Private Sub CreateFood()
        Dim maxX As Integer = (Me.ClientSize.Width - wallThickness * 2) \ blockSize
        Dim maxY As Integer = (Me.ClientSize.Height - wallThickness * 2) \ blockSize

        food = New Point(
            rand.Next(0, maxX) * blockSize + wallThickness,
            rand.Next(0, maxY) * blockSize + wallThickness
        )
    End Sub

    ' TIMER
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        MoveSnake()
        Me.Invalidate()
    End Sub

    'MOVE SNAKE 
    Private Sub MoveSnake()
        If Not gameRunning Then Exit Sub

        Dim head As Point = snake(0)

        Select Case direction
            Case "Up" : head.Y -= blockSize
            Case "Down" : head.Y += blockSize
            Case "Left" : head.X -= blockSize
            Case "Right" : head.X += blockSize
        End Select

        If head.X < wallThickness Or head.Y < wallThickness Or
           head.X >= Me.ClientSize.Width - wallThickness Or
           head.Y >= Me.ClientSize.Height - wallThickness Then
            GameOver()
            Exit Sub
        End If

        snake.Insert(0, head)

        For i As Integer = 1 To snake.Count - 1
            If snake(i) = head Then
                GameOver()
                Exit Sub
            End If
        Next

        If head = food Then
            score += 1
            lblScore.Text = "Score: " & score
            CreateFood()
        Else
            snake.RemoveAt(snake.Count - 1)
        End If
    End Sub

    ' GAME OVER
    Private Sub GameOver()
        Timer1.Stop()
        gameRunning = False
        showTryAgain = True
        btnStart.Visible = True
        cmbDifficulty.Visible = True
        Me.Invalidate()
    End Sub

    'DRAW GAME
    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)

        'Walls
        e.Graphics.FillRectangle(Brushes.Gray, 0, 0, Me.ClientSize.Width, wallThickness)
        e.Graphics.FillRectangle(Brushes.Gray, 0, Me.ClientSize.Height - wallThickness, Me.ClientSize.Width, wallThickness)
        e.Graphics.FillRectangle(Brushes.Gray, 0, 0, wallThickness, Me.ClientSize.Height)
        e.Graphics.FillRectangle(Brushes.Gray, Me.ClientSize.Width - wallThickness, 0, wallThickness, Me.ClientSize.Height)

        'Snake
        For i As Integer = 1 To snake.Count - 1
            e.Graphics.FillRectangle(Brushes.Green, snake(i).X, snake(i).Y, blockSize, blockSize)
        Next

        If snake.Count > 0 Then
            e.Graphics.FillRectangle(Brushes.LightGreen, snake(0).X, snake(0).Y, blockSize, blockSize)
        End If

        'Food
        e.Graphics.FillRectangle(Brushes.Red, food.X, food.Y, blockSize, blockSize)

        'Try Again
        If showTryAgain Then
            Dim font As New Font("Arial", 28, FontStyle.Bold)
            Dim text As String = "TRY AGAIN"
            Dim size As SizeF = e.Graphics.MeasureString(text, font)
            e.Graphics.DrawString(text, font, Brushes.White,
                                  (Me.ClientSize.Width - size.Width) / 2,
                                  (Me.ClientSize.Height - size.Height) / 2)
        End If
    End Sub

    'CONTROLS
    Private Sub Form1_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        Select Case e.KeyCode
            Case Keys.Up : If direction <> "Down" Then direction = "Up"
            Case Keys.Down : If direction <> "Up" Then direction = "Down"
            Case Keys.Left : If direction <> "Right" Then direction = "Left"
            Case Keys.Right : If direction <> "Left" Then direction = "Right"
        End Select
    End Sub

End Class
