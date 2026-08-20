using System.Diagnostics;
using OpenCvSharp;
using VideoFilter4K.Interfaces;

namespace VideoFilter4K.Services;

public class ProcesadorSecuencial : IProcesadorFiltro
{
    private static readonly int[,] SobelX = { { -1, 0, 1 }, { -2, 0, 2 }, { -1, 0, 1 } };
    private static readonly int[,] SobelY = { { -1, -2, -1 }, { 0, 0, 0 }, { 1, 2, 1 } };

    public unsafe (Mat ProcessedFrame, long ElapsedMs) Process(Mat inputGray)
    {
        int width = inputGray.Width;
        int height = inputGray.Height;
        Mat output = new Mat(height, width, MatType.CV_8UC1);

        Stopwatch sw = Stopwatch.StartNew();
        byte* srcPtr = (byte*)inputGray.Data;
        byte* dstPtr = (byte*)output.Data;
        int stride = (int)inputGray.Step();

        for (int y = 1; y < height - 1; y++)
        {
            for (int x = 1; x < width - 1; x++)
            {
                int gx = 0, gy = 0;
                for (int ky = -1; ky <= 1; ky++)
                {
                    for (int kx = -1; kx <= 1; kx++)
                    {
                        byte pixel = srcPtr[(y + ky) * stride + (x + kx)];
                        gx += pixel * SobelX[ky + 1, kx + 1];
                        gy += pixel * SobelY[ky + 1, kx + 1];
                    }
                }
                int magnitude = Math.Min(255, (int)Math.Sqrt(gx * gx + gy * gy));
                dstPtr[y * stride + x] = (byte)magnitude;
            }
        }

        sw.Stop();
        return (output, sw.ElapsedMilliseconds);
    }
}