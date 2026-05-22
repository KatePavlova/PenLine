using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;
using System.Xml.Serialization;


namespace PenLine
{
    public partial class Form1 : Form
    {
        Graphics gr;
        Point lastClick;
        Point[] marker = new Point[8];          
        int boxTop, boxLeft;
        int boxHeight, boxWidth;
        int curCircle, curMarker;
        int r_ = 0;
        int deltaX, deltaY;
        float scaleX, scaleY;
        bool mousePressed = false;

        Color colorPen = Color.Blue;
        int widthPen = 3;
        private int sizeMarker = 10;
        int divisions = 50;
        double EPS = 1e-6;

        Bitmap fileImg;
        Bitmap drawingLayer;
        State currentState = State.Edit;
        int numCircle = -1, numLine = 0;  
        int imgx = 0;
        int imgy = 0;                
        bool closed = false;
        float zoom = 1;
        
        List<List<CircleData>> oldLines;
        BetaSpline betaSplines = new BetaSpline();

        

        private enum State
        {
            Edit,
            AddCircle,
            MoveCircle,
            ResizeCircle,
            PinCircle,
            DistortLines,
            MoveMarker,
            None
        }

        public Form1()
        {
            InitializeComponent();
            fileImg = new Bitmap(1, 1);
            drawingLayer = new Bitmap(1, 1);            
            this.DoubleBuffered = true;
            ToolStripControlHost hostGeneratedCount = 
                new ToolStripControlHost(updownGeneratedCount);
            ToolStripControlHost hostWidth = 
                new ToolStripControlHost(updownWidth);
            ToolStripControlHost hostb1 = 
                new ToolStripControlHost(updownBevel);
            ToolStripControlHost hostb2 = 
                new ToolStripControlHost(updownTension);
            toolStrip1.Items.Insert(13, hostGeneratedCount);
            toolStrip1.Items.Insert(15, hostWidth);
            toolStrip1.Items.Insert(17, hostb1);
            toolStrip1.Items.Insert(19, hostb2);      
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            gr = this.CreateGraphics();
            betaSplines.lines.Add(new List<CircleData>());
            setActiveButton(addCircleButton);
        }

        private Point RealePoint(Point e)
        {
            Point reale = new Point(
                    (int)((e.X / zoom - imgx) * scaleX),
                    (int)((e.Y / zoom - imgy) * scaleY)
            );
            return reale;
        }

        private double NormL2(double[] data)
        {
            double sum = 0;
            foreach (var x in data)
                sum += x * x;
            return Math.Sqrt(sum);
        }

        private bool isOnCircle(Point pos)
        {
            for (int i = 0; i <= numCircle; ++i)
            {
                if (Math.Pow(betaSplines.lines[numLine][i].X - pos.X, 2) +
                    Math.Pow(betaSplines.lines[numLine][i].Y - pos.Y, 2) <= 
                    Math.Pow(betaSplines.lines[numLine][i].R + 4, 2)
                    &&
                    Math.Pow(betaSplines.lines[numLine][i].X - pos.X, 2) +
                    Math.Pow(betaSplines.lines[numLine][i].Y - pos.Y, 2) >= 
                    Math.Pow(betaSplines.lines[numLine][i].R - 4, 2))
                {
                    curCircle = i;
                    return true;
                }
            }

            return false;
        }
        private bool isInsideCircle(Point pos)
        {
            for (int i = 0; i <= numCircle; ++i)
            {
                if (Math.Pow(betaSplines.lines[numLine][i].X - pos.X, 2) + 
                    Math.Pow(betaSplines.lines[numLine][i].Y - pos.Y, 2) <= 
                    Math.Pow(betaSplines.lines[numLine][i].R, 2))
                {
                    curCircle = i;
                    return true;
                }
            }
            
            return false;
        }

        private bool isInsideMarker(Point pos)
        {
            int numMarker = marker.Length;
            for (int i = 0; i < numMarker; ++i)
            {
                if (Math.Abs(marker[i].X - pos.X) < sizeMarker / 2 &&
                    Math.Abs(marker[i].Y - pos.Y) < sizeMarker / 2)
                {
                    curMarker = i;
                    return true;
                }
            }

            return false;
        }
        private double betaSpDerivative(int p1, int p2, int p3, int p4, double t)
        {            

            double[] b = new double[5];

            double beta1 = betaSplines.beta1;
            double beta2 = betaSplines.beta2;
            double b12 = beta1 * beta1;
            double b13 = beta1 * b12;
            double delta = (2 * b13 + 4 * b12 + 4 * beta1 + beta2 + 2) * 1.0;
            double alpha = b13;
            double mu = 2 * b12 + beta2;
            double nu = b12 + beta1 + beta2;

            b[0] = (-2 * alpha * p1 + 2 * (alpha + nu) * p2 - 2 * (nu + 1) * p3 + 2 * p4) / delta;
            b[1] = (6 * alpha * p1 - 3 * (2 * alpha + mu) * p2 + 3 * mu * p3) / delta;
            b[2] = (-6 * alpha * p1 + 6 * (alpha - beta1) * p2 + 6 * beta1 * p3) / delta;

            double res = 3 * b[0] * t * t + 2 * b[1] * t + b[2];            

            return res;
        }
        private double betaSp(int p1, int p2, int p3, int p4, double t)
        {
            double[] b = new double[5];

            double beta1 = betaSplines.beta1;
            double beta2 = betaSplines.beta2;
            double b12 = beta1 * beta1;
            double b13 = beta1 * b12;
            double delta = (2 * b13 + 4 * b12 + 4 * beta1 + beta2 + 2) * 1.0;
            double alpha = b13;
            double mu = 2 * b12 + beta2;
            double nu = b12 + beta1 + beta2;

            b[0] = (-2 * alpha * p1 + 2 * (alpha + nu) * p2 - 2 * (nu + 1) * p3 + 2 * p4) / delta;
            b[1] = (6 * alpha * p1 - 3 * (2 * alpha + mu) * p2 + 3 * mu * p3) / delta;
            b[2] = (-6 * alpha * p1 + 6 * (alpha - beta1) * p2 + 6 * beta1 * p3) / delta;
            b[3] = (2 * alpha * p1 + (4 * (b12 + beta1) + beta2) * p2 + 2 * p3) / delta;            
            
            double res = (b[2] + t * (b[1] + t * b[0])) * t + b[3];
            return res;
        }

        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {       
            
            if (e.Button == MouseButtons.Left)
            {
                
                Point mousePos = RealePoint(e.Location);
                mousePressed = true;

                Cursor currentCursor = Cursor.Current;
                
                lastClick = mousePos;
                if (currentCursor == Cursors.SizeAll)
                {
                    currentState = State.MoveCircle;
                    deltaX = 
                        mousePos.X - betaSplines.lines[numLine][curCircle].X;
                    deltaY = 
                        mousePos.Y - betaSplines.lines[numLine][curCircle].Y;
                }
                else if (currentCursor == Cursors.Hand)
                {
                    currentState = State.ResizeCircle;
                }
                else if (currentCursor == Cursors.Arrow)
                {
                    if (betaSplines.lines[numLine][curCircle].Pinned)
                    {
                        if (numCircle >= 4 + 1)
                        {
                            betaSplines.lines[numLine].RemoveAt(curCircle);
                            betaSplines.lines[numLine].RemoveAt(curCircle);
                            betaSplines.lines[numLine][curCircle].Pinned = false;
                            numCircle -= 2;                            

                        }
                    }
                    else
                    {
                        CircleData newCircle = new CircleData(
                            betaSplines.lines[numLine][curCircle].X,
                            betaSplines.lines[numLine][curCircle].Y, 
                            betaSplines.lines[numLine][curCircle].R, 
                            true
                        );
                        betaSplines.lines[numLine].RemoveAt(curCircle);
                        betaSplines.lines[numLine].Insert(curCircle, newCircle);
                        betaSplines.lines[numLine].Insert(curCircle, newCircle);
                        betaSplines.lines[numLine].Insert(curCircle, newCircle);

                        numCircle += 2;
                        
                    }
                    if (closed)
                    {

                        for (int i = 0; i < 3; ++i)
                        {
                            betaSplines.lines[numLine][numCircle - i] = 
                                betaSplines.lines[numLine][2 - i];
                        }
                        
                        
                    }
                    drawScreen();
                }
                else if (
                    currentCursor == Cursors.SizeNESW || 
                    currentCursor == Cursors.SizeNS ||
                    currentCursor == Cursors.SizeNWSE || 
                    currentCursor == Cursors.SizeWE
                )
                {
                    currentState = State.MoveMarker;
                    deltaX = mousePos.X - marker[curMarker].X;
                    deltaY = mousePos.Y - marker[curMarker].Y;
                }

            }
        }


        private void pictureBox1_MouseUp(object sender, MouseEventArgs e)
        {      
            if (e.Button == MouseButtons.Left && mousePressed)
            {
                Point mousePos = RealePoint(e.Location);
                mousePressed = false;

                if (currentState == State.AddCircle)
                {
                    r_ = 0;

                    int r = Math.Max((int)Math.Round(NormL2(
                        new double[] { mousePos.X - lastClick.X, 
                            mousePos.Y - lastClick.Y })), 1);
                    numCircle += 3;
                    CircleData newCircle = 
                        new CircleData(lastClick.X, lastClick.Y, r, true);
                    betaSplines.lines[numLine].Add(newCircle);
                    betaSplines.lines[numLine].Add(newCircle);
                    betaSplines.lines[numLine].Add(newCircle);
                    drawScreen();
                }
                else if (currentState == State.PinCircle || 
                    currentState == State.DistortLines) return;
                else if (currentState == State.MoveMarker) 
                    currentState = State.DistortLines;
                else { 
                    currentState = State.Edit;
                    setActiveButton(editButton);
                }
            }
        }

        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            
            Point mousePos = RealePoint(e.Location);

            if (currentState == State.AddCircle && mousePressed)
            {

                r_ = Math.Max((int)Math.Round(NormL2(
                    new double[] { 
                        mousePos.X - lastClick.X, mousePos.Y - lastClick.Y 
                    })), 1);
                drawScreen();
            }
            else if (currentState == State.Edit)
            {
                if (isOnCircle(mousePos)) pictureBox1.Cursor = Cursors.Hand;                
                else if (isInsideCircle(mousePos)) 
                    pictureBox1.Cursor = Cursors.SizeAll;
                else pictureBox1.Cursor = Cursors.Cross;
            }
            else if (currentState == State.DistortLines)
            {
                if (isInsideMarker(mousePos))
                {
                    if (curMarker == 0 || curMarker == 4)
                    {
                        pictureBox1.Cursor = Cursors.SizeNWSE;
                    }
                    else if (curMarker == 2 || curMarker == 6)
                    {
                        pictureBox1.Cursor = Cursors.SizeNESW;
                    }
                    else if (curMarker == 1 || curMarker == 5)
                    {
                        pictureBox1.Cursor = Cursors.SizeNS;
                    }
                    else if (curMarker == 3 || curMarker == 7)
                    {
                        pictureBox1.Cursor = Cursors.SizeWE;
                    }

                }
                else pictureBox1.Cursor = Cursors.Cross;
            }
            else if (currentState == State.PinCircle)
            {
                if (isInsideCircle(mousePos)) 
                    pictureBox1.Cursor = Cursors.Arrow;
                else pictureBox1.Cursor = Cursors.Cross;
            }
            else if (currentState == State.ResizeCircle)
            {
                betaSplines.lines[numLine][curCircle].R = (int)Math.Round(
                    NormL2(new double[] { 
                        mousePos.X - betaSplines.lines[numLine][curCircle].X,
                        mousePos.Y - betaSplines.lines[numLine][curCircle].Y 
                    }));
                drawScreen();
            }
            else if (currentState == State.MoveCircle)
            {
                betaSplines.lines[numLine][curCircle].X = mousePos.X - deltaX;
                betaSplines.lines[numLine][curCircle].Y = mousePos.Y - deltaY;
                drawScreen();
            }
            else if (currentState == State.MoveMarker)
            {
                editMarker(mousePos);
                linesDistort();
                drawScreen();
            }
        }
        protected override void OnMouseWheel(MouseEventArgs e)
        {                     
            if (ModifierKeys == Keys.Control)
            {
                float oldzoom = zoom;
                float step = 1.1F;

                if (e.Delta > 0)
                {
                    zoom *= step;
                }

                else if (e.Delta < 0)
                {
                    zoom = Math.Max(zoom / step, 0.01F);
                }

                MouseEventArgs mouse = e as MouseEventArgs;
                Point mousePosNow = mouse.Location;

                int x = mousePosNow.X - pictureBox1.Location.X;
                int y = mousePosNow.Y - pictureBox1.Location.Y;

                int oldimagex = (int)(x / oldzoom);
                int oldimagey = (int)(y / oldzoom);

                int newimagex = (int)(x / zoom);
                int newimagey = (int)(y / zoom);

                imgx = newimagex - oldimagex + imgx;
                imgy = newimagey - oldimagey + imgy;

                pictureBox1.Refresh();
            }           
        }
        private void openButton_Click(object sender, EventArgs e)
        {            
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Title = "Open Image";
                dlg.Filter = "Image Files|*.jpg;*.bmp;*.png";

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    currentState = State.AddCircle;
                    setActiveButton(addCircleButton);
                    pictureBox1.Cursor = Cursors.Cross;
                    betaSplines.lines.Clear();                    
                    numLine = -1;
                    createNewLine();

                    fileImg = new Bitmap(dlg.FileName);
                    
                    drawingLayer = new Bitmap(fileImg.Width, fileImg.Height);
                    drawingLayer.SetResolution(
                        fileImg.HorizontalResolution, 
                        fileImg.VerticalResolution
                        );
                    scaleX = drawingLayer.HorizontalResolution / gr.DpiY;
                    scaleY = drawingLayer.VerticalResolution / gr.DpiX;

                    zoom = Math.Min(
                            ((float)pictureBox1.Height / (float)fileImg.Height)
                            * (fileImg.VerticalResolution / gr.DpiY),
                            ((float)pictureBox1.Width / (float)fileImg.Width) *
                            (fileImg.HorizontalResolution / gr.DpiX)
                    );                    
                    imgx = 0;
                    imgy = 0;

                    pictureBox1.Refresh();


                }
            }
            
        }

        private Rectangle boundingBox()
        {
            int xmin = betaSplines.lines[0][0].X;
            int xmax = betaSplines.lines[0][0].X;

            int ymin = betaSplines.lines[0][0].Y;
            int ymax = betaSplines.lines[0][0].Y;

            foreach (var line in betaSplines.lines)
            {
                foreach (var circle in line)
                {                    
                    xmin = Math.Min(xmin, circle.X);
                    xmax = Math.Max(xmax, circle.X);
                    ymin = Math.Min(ymin, circle.Y);
                    ymax = Math.Max(ymax, circle.Y);
                }
            }

            boxLeft = xmin; boxTop = ymin;
            boxHeight = ymax - ymin; boxWidth = xmax - xmin;
            return new Rectangle(xmin, ymin, xmax - xmin, ymax - ymin);
        }

        int BilinearInterpolation(
            float x, float y, float p10, float p01, float p11
            )
        {
            return (int)Math.Round(
                p10 * x * (1 - y) + p01 * (1 - x) * y + p11 * x * y
                );
        }

        private void startDistort()
        {                   
            Rectangle box = boundingBox();
            oldLines = betaSplines.Clone().lines;
            marker[0] = new Point(box.Left, box.Top);
            marker[2] = new Point(box.Left + box.Width, box.Top);
            marker[4] = new Point(box.Left + box.Width, box.Top + box.Height);
            marker[6] = new Point(box.Left, box.Top + box.Height);
            updateMarkers();         
        }

        private void linesDistort()
        {
            Point p00 = new Point(marker[0].X, marker[0].Y);
            Point p10 = new Point(
                marker[2].X - marker[0].X, marker[2].Y - marker[0].Y
                );
            Point p01 = new Point(
                marker[6].X - marker[0].X, marker[6].Y - marker[0].Y
                );
            Point p11 = new Point(
                marker[4].X - marker[0].X, marker[4].Y - marker[0].Y
                );
                       
            for (int i = 0; i <= numLine; ++i)
            {
                int circleCount = betaSplines.lines[i].Count;
                int j = 0;
                while (j < circleCount)
                {
                    PointF normPoint = new PointF((float)(
                        oldLines[i][j].X - boxLeft) / boxWidth, 
                        (float)(oldLines[i][j].Y - boxTop) / boxHeight
                        );
                    betaSplines.lines[i][j].X = p00.X + BilinearInterpolation(
                            normPoint.X, normPoint.Y, p10.X, p01.X, p11.X
                            );
                    betaSplines.lines[i][j].Y = p00.Y + BilinearInterpolation(
                        normPoint.X, normPoint.Y, p10.Y, p01.Y, p11.Y
                        );
                    if (betaSplines.lines[i][j].Pinned)
                    {
                        j += 3;
                    }
                    else ++j;
                }
            }

        }

        private int getPrevMarker(int i)
        {
            int numMarker = marker.Length;
            return (i - 1 + numMarker) % numMarker;
        }

        private int getNextMarker(int i)
        {
            int numMarker = marker.Length;
            return (i + 1 + numMarker) % numMarker;
        }

        private void updateMarkers()
        {
            int markerLength = marker.Length;
            for (int i = 1; i < markerLength; i += 2)
            {
                int prev = getPrevMarker(i);
                int next = getNextMarker(i);
                marker[i] = new Point(
                    Math.Abs(marker[prev].X + marker[next].X) / 2,
                    Math.Abs(marker[prev].Y + marker[next].Y) / 2
                );                
            }
        }
        private void editMarker(Point e)
        {
            Point mousePos = new Point(e.X, e.Y);
            Cursor currentCursor = Cursor.Current;
            int markerLength = marker.Length;
            Point prevPos = new Point(marker[curMarker].X, marker[curMarker].Y);
            marker[curMarker] = new Point(
                mousePos.X - deltaX, mousePos.Y - deltaY
                );
            Point offset = new Point(
                marker[curMarker].X - prevPos.X, marker[curMarker].Y - prevPos.Y
                );
            
            if (currentCursor == Cursors.SizeNS || currentCursor == Cursors.SizeWE)
            {
                int prev = getPrevMarker(curMarker);                
                int next = getNextMarker(curMarker);
                marker[prev].X += offset.X;
                marker[prev].Y += offset.Y;
                marker[next].X += offset.X;
                marker[next].Y += offset.Y;
            }
            updateMarkers();
        }

        private void generateRandomDistort(string outDir)
        {
            if (betaSplines.NoLines()) return;            
            startDistort();
            BetaSpline CloneLines = betaSplines.Clone();
            Point[] oldMarker = (Point[])marker.Clone();            
            int markerLength = marker.Length;
            float maxShiftX = boxWidth / 10;
            float maxShiftY = boxHeight / 10;
            Random random = new Random();
            int cntGen = (int)updownGeneratedCount.Value;
            Bitmap bmp = new Bitmap(drawingLayer.Width, drawingLayer.Height);
            bmp.SetResolution(
                drawingLayer.HorizontalResolution, 
                drawingLayer.VerticalResolution
            );
            Graphics g = Graphics.FromImage(bmp);
            for (int j = 0; j < cntGen; ++j)
            {
                for (int i = 0; i < markerLength; i += 2)
                {
                    int offsetX = (int)(random.NextDouble() * 
                        (2 * maxShiftX) - maxShiftX);
                    int offsetY = (int)(random.NextDouble() * 
                        (2 * maxShiftY) - maxShiftY);
                    marker[i] = new Point(
                        oldMarker[i].X + offsetX, 
                        oldMarker[i].Y + offsetY
                    );
                }
                updateMarkers();
                linesDistort();
                g.Clear(Color.White);
                drawLines(g, Color.Black);
                var path = Path.Combine(outDir, $"image_{j:D05}.bmp");
                bmp.Save(path, ImageFormat.Bmp);
                
            }
            betaSplines = CloneLines;
            MessageBox.Show("Operation was completed successfully", "Success", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void drawBoundingBox()
        {
            Graphics g = Graphics.FromImage(drawingLayer);
            Pen blackPen = new Pen(Color.Black, widthPen);
            g.DrawPolygon(blackPen, new Point[] {
                marker[0],
                marker[2],
                marker[4],
                marker[6]
            });
            foreach (var mark in marker) {
                g.FillRectangle(
                    new SolidBrush(Color.White),
                    mark.X - sizeMarker / 2,
                    mark.Y - sizeMarker / 2,
                    sizeMarker,
                    sizeMarker

                );
                g.DrawRectangle(
                    blackPen,
                    mark.X - sizeMarker / 2,
                    mark.Y - sizeMarker / 2,
                    sizeMarker,
                    sizeMarker

                );
            }
            
        }

        

        private void drawLines(Graphics g,Color? colorBrush = null)
        {
            
                       
            SolidBrush blackBrush = new SolidBrush(colorBrush ?? Color.DimGray);

            List<List<PointF>> pointsTriang = new List<List<PointF>>();
            CircleData p0, p1, p2, p3;
            bool start;
            double x = 0, y = 0, r = 0, x_d = 0, y_d = 0, r_d = 0, A = 0, B = 0;



            for (int k = 0; k <= numLine; ++k)
            {
                int cntCircles = betaSplines.lines[k].Count;
                start = true;
                if (cntCircles >= 4)
                {
                    for (int i = 0; i <= cntCircles - 4; ++i)
                    {
                        
                        pointsTriang.Add(new List<PointF>());
                        for (int j = 0; j <= divisions; ++j)
                        {
                            double t = j * 1.0 / divisions;
                            if (j == 0) t += EPS;
                            else if (t == 1) t -= EPS;
                            p0 = betaSplines.lines[k][i];
                            p1 = betaSplines.lines[k][i + 1];
                            p2 = betaSplines.lines[k][i + 2];
                            p3 = betaSplines.lines[k][i + 3];
                            x = betaSp(p0.X, p1.X, p2.X, p3.X, t);
                            y = betaSp(p0.Y, p1.Y, p2.Y, p3.Y, t);
                            r = betaSp(p0.R, p1.R, p2.R, p3.R, t);
                            if (start)
                            {
                                g.FillEllipse(blackBrush, 
                                    (float)(x - r), (float)(y - r), 
                                    (float)(r * 2), (float)(r * 2));
                                start = false;
                            }
                            x_d = betaSpDerivative(p0.X, p1.X, p2.X, p3.X, t);
                            y_d = betaSpDerivative(p0.Y, p1.Y, p2.Y, p3.Y, t);
                            r_d = betaSpDerivative(p0.R, p1.R, p2.R, p3.R, t);
                            if (x_d * x_d + y_d * y_d < r_d * r_d + EPS)
                            {
                                g.FillEllipse(blackBrush, 
                                    (float)(x - r), (float)(y - r), 
                                    (float)(r * 2), (float)(r * 2));
                                start = true;
                                pointsTriang.Add(new List<PointF>());
                                continue;
                            }
                                
                            A = r_d * r / (x_d * x_d + y_d * y_d);
                            B = r * Math.Sqrt(x_d * x_d + y_d * y_d - r_d * r_d) /
                                (x_d * x_d + y_d * y_d);


                            PointF H1 = new PointF(
                                (float)(x - A * x_d + B * y_d), 
                                (float)(y - A * y_d - B * x_d)
                                );
                            PointF H2 = new PointF(
                                (float)(x - A * x_d - B * y_d), 
                                (float)(y - A * y_d + B * x_d));                            
                            pointsTriang[pointsTriang.Count - 1].Add(H1);
                            pointsTriang[pointsTriang.Count - 1].Add(H2); 
                        }
                    }
                    g.FillEllipse(blackBrush, 
                        (float)(x - r), (float)(y - r), 
                        (float)(r * 2), (float)(r * 2));                        
                }
            }
            for (int i = 0; i < pointsTriang.Count; i++)
            {
                if (pointsTriang[i].Count < 4) continue;
                for (int j = 0; j < pointsTriang[i].Count - 2; j += 2)
                {
                    PointF[] quadPoints = new PointF[] { 
                        pointsTriang[i][j], pointsTriang[i][j + 1], 
                        pointsTriang[i][j + 3], pointsTriang[i][j + 2] };
                    g.FillPolygon(blackBrush, quadPoints);

                }
            }
        }


        private void drawScreen()
        {
            Graphics g = Graphics.FromImage(drawingLayer);
            g.Clear(Color.Transparent);
            drawLines(g);
            Pen bluePen = new Pen(colorPen, widthPen);
            for (int i = 0; i <= numCircle; i++)
            {
                g.DrawEllipse(
                    bluePen,
                    betaSplines.lines[numLine][i].X - betaSplines.lines[numLine][i].R,
                    betaSplines.lines[numLine][i].Y - betaSplines.lines[numLine][i].R,
                    betaSplines.lines[numLine][i].R * 2,
                    betaSplines.lines[numLine][i].R * 2);
            }

            if (currentState == State.AddCircle)
            {
                g.DrawEllipse(
                    bluePen,
                    lastClick.X - r_,
                    lastClick.Y - r_,
                    r_ * 2,
                    r_ * 2);
            }

            if (currentState == State.DistortLines || currentState == State.MoveMarker) drawBoundingBox();

            pictureBox1.Refresh();
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.HighSpeed;
            e.Graphics.CompositingQuality = CompositingQuality.HighSpeed;
            e.Graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
            e.Graphics.ScaleTransform(zoom, zoom);
            e.Graphics.DrawImage(fileImg, imgx, imgy);
            e.Graphics.DrawImage(drawingLayer, imgx, imgy);
            
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            widthPen = (int)updownWidth.Value;
            drawScreen();
        }

        private void addCircleButton_Click(object sender, EventArgs e)
        {
            setActiveButton((ToolStripButton)sender);
            currentState = State.AddCircle;
            setActiveButton(addCircleButton);
            pictureBox1.Cursor = Cursors.Cross;
            drawScreen();
        }

        private void editButton_Click(object sender, EventArgs e)
        {
            setActiveButton((ToolStripButton)sender);
            currentState = State.Edit;
            drawScreen();
        }


        

        private void updownBevel_ValueChanged(object sender, EventArgs e)
        {
            betaSplines.beta1 = (int)updownBevel.Value;
            drawScreen();
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            foreach (ToolStripItem item in toolStrip1.Items)
            {
                if (item is ToolStripButton btn)
                {
                    btn.Checked = false;
                }
            }
            betaSplines.lines.Clear();
            numLine = -1;
            numCircle = -1;
            createNewLine();
            currentState = State.AddCircle;
            setActiveButton(addCircleButton);
            pictureBox1.Cursor = Cursors.Cross;


            drawScreen();
        }

        private void saveasButton_Click(object sender, EventArgs e)
        {
            foreach (ToolStripItem item in toolStrip1.Items)
            {
                if (item is ToolStripButton btn)
                {
                    btn.Checked = false;
                }
            }
            
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = "Save Image";
                sfd.Filter = "Image Files|*.png";
                sfd.DefaultExt = "png";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    Bitmap bmp = new Bitmap(drawingLayer.Width, 
                        drawingLayer.Height);
                    bmp.SetResolution(drawingLayer.HorizontalResolution,
                        drawingLayer.VerticalResolution);
                    Graphics g = Graphics.FromImage(bmp);
                    g.Clear(Color.White);
                    drawLines(g, Color.Black);
                    bmp.Save(sfd.FileName, ImageFormat.Png);
                }
            }
            
        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            
            if (closed)
            {
                betaSplines.lines[numLine].RemoveAt(numCircle);
                betaSplines.lines[numLine].RemoveAt(numCircle - 1);
                betaSplines.lines[numLine].RemoveAt(numCircle - 2);
                numCircle -= 3;
                SetClosed(false);   
            }
            else
            {
                betaSplines.lines[numLine].Add(betaSplines.lines[numLine][0]);
                betaSplines.lines[numLine].Add(betaSplines.lines[numLine][1]);
                betaSplines.lines[numLine].Add(betaSplines.lines[numLine][2]);
                numCircle += 3;
                SetClosed(true);


            }
            drawScreen();
        }

        private void openlineButton_Click(object sender, EventArgs e)
        {
            
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Title = "Open Lines";
                dlg.Filter = "XML Files|*.xml";

                if (dlg.ShowDialog() == DialogResult.OK)
                {

                    currentState = State.AddCircle;
                    setActiveButton(addCircleButton);
                    pictureBox1.Cursor = Cursors.Cross;
                    betaSplines.lines.Clear();

                    XmlSerializer serializer = 
                        new XmlSerializer(typeof(BetaSpline));
                    using (FileStream fs = 
                        new FileStream(dlg.FileName, FileMode.Open))
                    {
                        betaSplines = serializer.Deserialize(fs) as BetaSpline;
                    }
                    updownBevel.Value = betaSplines.beta1;
                    updownTension.Value = betaSplines.beta2;
                    numLine = betaSplines.lines.Count - 1;                    
                    numCircle = betaSplines.lines[numLine].Count - 1;
                    createNewLine();

                    drawScreen();


                }
            }
        }

        private void savelineButton_Click(object sender, EventArgs e)
        {
            foreach (ToolStripItem item in toolStrip1.Items)
            {
                if (item is ToolStripButton btn)
                {
                    btn.Checked = false;
                }
            }
            

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = "Save Lines";
                sfd.Filter = "XML Files|*.xml";
                sfd.DefaultExt = "xml";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    for (int i = 0; i <= numLine; ++i)
                    {
                        int cntCircle = betaSplines.lines[i].Count;
                        for (int j = 0; j < cntCircle; ++j)
                        {
                            betaSplines.lines[i][j].Pinned = false;
                        }
                    }
                    XmlSerializer serializer = 
                        new XmlSerializer(typeof(BetaSpline));
                    using (FileStream fs = 
                        new FileStream(sfd.FileName, FileMode.Create))
                    {
                        serializer.Serialize(fs, betaSplines);
                    }
                    

                }
            }
            createNewLine();
            drawScreen();
        }
        private void pinButton_Click(object sender, EventArgs e)
        {
            setActiveButton((ToolStripButton)sender);
            currentState = State.PinCircle;
            drawScreen();
        }
        private void distortButton_Click(object sender, EventArgs e)
        {
            setActiveButton((ToolStripButton)sender);
            
            if (!betaSplines.NoLines())
            {
                createNewLine();
                currentState = State.DistortLines;                
                startDistort();
            }
            else
            {
                currentState = State.None;
            }
            drawScreen();
        }

        private void startButton_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dlg = new FolderBrowserDialog())
            {

                dlg.Description = "Select folder";
                dlg.ShowNewFolderButton = true;

                if (dlg.ShowDialog(this) == DialogResult.OK)
                    {
                        string selectedFolder = dlg.SelectedPath;
                        generateRandomDistort(selectedFolder);
                }                    
            }            
        }
        private void createNewLine()
        {
            if (numCircle > -1 || numLine == -1)
            {
                if (numCircle > -1 && numCircle < 3 )
                {
                    betaSplines.lines.RemoveAt(numLine);
                    numLine -= 1;
                }
                betaSplines.lines.Add(new List<CircleData>());
                numCircle = -1;
                numLine += 1;
                SetClosed(false);
            }
        }

        

        private void updownTension_ValueChanged(object sender, EventArgs e)
        {
            betaSplines.beta2 = (int)updownTension.Value;
            drawScreen();
        }
        private void SetClosed(bool flag)
        {
            closed = flag;
            addCircleButton.Enabled = !flag;
            if (currentState == State.AddCircle && flag)
            {
                currentState = State.Edit;
                setActiveButton(editButton);
            }
        }

        private void NewLine_Click(object sender, EventArgs e)
        {
            foreach (ToolStripItem item in toolStrip1.Items)
            {
                if (item is ToolStripButton btn)
                {
                    btn.Checked = false;
                }
            }
            currentState = State.AddCircle;
            setActiveButton(addCircleButton);
            pictureBox1.Cursor = Cursors.Cross;
            createNewLine();
            drawScreen();
        }
        private void setActiveButton(ToolStripButton clicked)
        {
            foreach (ToolStripItem item in toolStrip1.Items)
            {
                if (item is ToolStripButton btn)
                {                    
                    btn.Checked = false;
                }
            }
            clicked.Checked = true;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            const int WM_KEYDOWN = 0x100;
            const int WM_SYSKEYDOWN = 0x104;

            if ((msg.Msg == WM_KEYDOWN) || (msg.Msg == WM_SYSKEYDOWN))
            {
                switch (keyData)
                {
                    case Keys.Right:
                        imgx -= (int)(pictureBox1.Width * 0.1f / zoom);
                        pictureBox1.Refresh();
                        break;

                    case Keys.Left:
                        imgx += (int)(pictureBox1.Width * 0.1f / zoom);
                        pictureBox1.Refresh();
                        break;

                    case Keys.Down:
                        imgy -= (int)(pictureBox1.Height * 0.1f / zoom);
                        pictureBox1.Refresh();
                        break;

                    case Keys.Up:
                        imgy += (int)(pictureBox1.Height * 0.1f / zoom);
                        pictureBox1.Refresh();
                        break;

                    case Keys.PageDown:
                        imgy -= (int)(pictureBox1.Height * 0.90f / zoom);
                        pictureBox1.Refresh();
                        break;

                    case Keys.PageUp:
                        imgy += (int)(pictureBox1.Height * 0.90f / zoom);
                        pictureBox1.Refresh();
                        break;
                }
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
