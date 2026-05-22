using System.Collections.Generic;

namespace PenLine
{
    public class CircleData
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int R { get; set; }
        public bool Pinned { get; set; }

        public CircleData() { }

        public CircleData(int x, int y, int r, bool pinned)
        {
            X = x;
            Y = y;
            R = r;
            Pinned = pinned;
        }

        public CircleData(CircleData other)
        {
            X = other.X;
            Y = other.Y;
            R = other.R;
            Pinned = other.Pinned;
        }
    }

    public class BetaSpline
    {
        public int beta1 { get; set; }
        public int beta2 { get; set; }

        public List<List<CircleData>> lines { get; set; }
        public BetaSpline()
        {
            beta1 = 1;
            beta2 = 0;
            lines = new List<List<CircleData>>();
        }

        public BetaSpline(int b1, int b2, List<List<CircleData>> l)
        {
            beta1 = b1;
            beta2 = b2;
            lines = l;
        }

        public bool NoLines()
        {
            return lines[0].Count < 4;
        }
        public BetaSpline Clone()
        {
            List<List<CircleData>> cloneLines = new List<List<CircleData>>();
            int cntLine = lines.Count;
            for (int i = 0; i < cntLine; ++i)
            {
                cloneLines.Add(new List<CircleData>());
                int cntCircle = lines[i].Count;
                int j = 0;
                while (j < cntCircle)
                {
                    if (lines[i][j].Pinned == false)
                    {
                        cloneLines[i].Add(new CircleData(lines[i][j]));
                        j++;
                    }
                    else
                    {
                        CircleData pinnedCircle = new CircleData(lines[i][j]);
                        cloneLines[i].Add(pinnedCircle);
                        cloneLines[i].Add(pinnedCircle);
                        cloneLines[i].Add(pinnedCircle);
                        j += 3;

                    }
                }
            }

            return new BetaSpline(beta1, beta2, cloneLines);
        }
    }
}
