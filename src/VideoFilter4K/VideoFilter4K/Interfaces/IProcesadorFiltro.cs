using OpenCvSharp;

namespace VideoFilter4K.Interfaces;

public interface IProcesadorFiltro
{
    
    (Mat ProcessedFrame, long ElapsedMs) Process(Mat inputGray);
}