using Application.Features.Faces.Rules;
using Application.Services.Repositories;
using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;
using DlibDotNet.Dnn;
using DlibDotNet;
using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using System.Drawing;
using Rectangle = System.Drawing.Rectangle;
using Point = System.Drawing.Point;
using System.Text;
using System.Reflection.Emit;
using Application.Features.Payments.Commands.Create;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Services.Faces;

public class FaceManager : IFaceService
{
    private readonly IFaceRepository _faceRepository;
    private readonly FaceBusinessRules _faceBusinessRules;
    private VideoCapture _capture;
    private ShapePredictor _shapePredictor;
    private LossMetric _lossMetric;
    private List<Card> _knownFaces;
    private readonly ICardRepository _cardRepository;
    private CancellationTokenSource _cancellationTokenSource;
    private TaskCompletionSource<Card> _taskCompletionSource;
    private bool _disposed = false;



    public FaceManager(IFaceRepository faceRepository, FaceBusinessRules faceBusinessRules, ICardRepository cardRepository)
    {
        _shapePredictor = ShapePredictor.Deserialize(@"C:\\Users\\Enes\\Desktop\\PaymentProject\\PaymentProject\\src\\paymentProject\\Application\\Services\\Faces\\shape_predictor_68_face_landmarks.dat");
        _lossMetric = LossMetric.Deserialize(@"C:\\Users\\Enes\\Desktop\\PaymentProject\\PaymentProject\\src\\paymentProject\\Application\\Services\\Faces\\dlib_face_recognition_resnet_model_v1.dat");
        _faceRepository = faceRepository;
        _faceBusinessRules = faceBusinessRules;
        //_capture = new VideoCapture(0);
        //_capture.ImageGrabbed += ProcessFrameHandler;
        _cardRepository = cardRepository;
        _knownFaces = _cardRepository.GetCard();
    }

    public async Task<Face?> GetAsync(
        Expression<Func<Face, bool>> predicate,
        Func<IQueryable<Face>, IIncludableQueryable<Face, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        Face? face = await _faceRepository.GetAsync(predicate, include, withDeleted, enableTracking, cancellationToken);
        return face;
    }

    public async Task<IPaginate<Face>?> GetListAsync(
        Expression<Func<Face, bool>>? predicate = null,
        Func<IQueryable<Face>, IOrderedQueryable<Face>>? orderBy = null,
        Func<IQueryable<Face>, IIncludableQueryable<Face, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        IPaginate<Face> faceList = await _faceRepository.GetListAsync(
            predicate,
            orderBy,
            include,
            index,
            size,
            withDeleted,
            enableTracking,
            cancellationToken
        );
        return faceList;
    }

    public async Task<Face> AddAsync(Face face)
    {
        Face addedFace = await _faceRepository.AddAsync(face);

        return addedFace;
    }

    public async Task<Face> UpdateAsync(Face face)
    {
        Face updatedFace = await _faceRepository.UpdateAsync(face);

        return updatedFace;
    }

    public async Task<Face> DeleteAsync(Face face, bool permanent = false)
    {
        Face deletedFace = await _faceRepository.DeleteAsync(face);

        return deletedFace;
    }


    public void ProcessFrameHandler(object sender, EventArgs e)
    {
        var frame = new Mat();
        _capture.Retrieve(frame);

        var card = ProcessFrame(frame);
        if (card != null)
        {
            _taskCompletionSource.TrySetResult(card);
            _capture.Stop(); // Kamerayý durdur
            _capture.Dispose(); // Kamerayý serbest býrak

        }
    }
    public void ProcessFrameHandler1(object sender, EventArgs e)
    {
        try
        {
            if (!(sender is VideoCapture capture)) return;

            using (var frame = new Mat())
            {
                if (!capture.Retrieve(frame)) return;
                var card = ProcessFrame(frame);
                if (card != null)
                    _taskCompletionSource?.TrySetResult(card);
            }
        }
        catch (Exception ex)
        {
            _taskCompletionSource?.TrySetException(ex);
        }

    }
    public async Task<Card> StartFaceRecognitionAsync(int durationSeconds)
    {
        _cancellationTokenSource = new CancellationTokenSource();
        var token = _cancellationTokenSource.Token;
        _capture.Start();

        Task.Delay(2000);
        _taskCompletionSource = new TaskCompletionSource<Card>();
        try
        {
            var task = Task.Run(() => ProcessFrameAsync(token), token);
            if (await Task.WhenAny(_taskCompletionSource.Task, Task.Delay(durationSeconds * 1000, token)) == _taskCompletionSource.Task)
            {
                // Yüz tespit edildi ve task tamamlandý.
                return await _taskCompletionSource.Task;

            }
            else
            {
                // Süre doldu ve yüz tespit edilemedi.
                throw new TimeoutException("Face recognition timed out.");
            }
        }
        finally
        {
            _capture.Stop();
            _capture.Dispose(); // Kamerayý serbest býrak
            _cancellationTokenSource.Cancel();
        }
    }
    public async Task<Card> StartFaceRecognitionAsync1(int durationSeconds)
    {
        _cancellationTokenSource = new CancellationTokenSource();
        _taskCompletionSource = new TaskCompletionSource<Card>();
        var token = _cancellationTokenSource.Token;

        using (var capture = new VideoCapture(0))
        {
            capture.ImageGrabbed += ProcessFrameHandler1;
            capture.Start();

            try
            {
                var timeoutTask = Task.Delay(durationSeconds * 1000, token);
                var completedTask = await Task.WhenAny(_taskCompletionSource.Task, timeoutTask);
                if (completedTask == _taskCompletionSource.Task)
                {
                    return await _taskCompletionSource.Task;
                }
                else
                {
                    throw new TimeoutException("Face recognition timed out.");
                }
                    

                //var task = Task.Run(() => ProcessFrameAsync(token), token);
                //if (await Task.WhenAny(_taskCompletionSource.Task, Task.Delay(durationSeconds * 1000, token)) == _taskCompletionSource.Task)
                //{
                //    // Yüz tespit edildi ve task tamamlandý.
                //    return await _taskCompletionSource.Task;

                //}
                //else
                //{
                //    // Süre doldu ve yüz tespit edilemedi.
                //    throw new TimeoutException("Face recognition timed out.");
                //}
            }
            finally
            {
                capture.ImageGrabbed -= ProcessFrameHandler1;
                capture.Stop();
                capture.Dispose(); // Kamerayý serbest býrak
                _cancellationTokenSource.Cancel();
            }
        }
        
    }

    public async Task<Card> ProcessFrameAsync(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            if (_capture.QueryFrame() is Mat frame)
            {
                var card = await Task.Run(() => ProcessFrame(frame));
                if (card != null)
                {
                    return card;
                }
            }
        }

        throw new OperationCanceledException("Face recognition was canceled.");
    }


    public Card ProcessFrame(Mat frame)
    {

        //_shapePredictor = ShapePredictor.Deserialize(@"C:\\Users\\Enes\\Desktop\\PaymentProject\\PaymentProject\\src\\paymentProject\\Application\\Services\\Faces\\shape_predictor_68_face_landmarks.dat");
        //_lossMetric = LossMetric.Deserialize(@"C:\\Users\\Enes\\Desktop\\PaymentProject\\PaymentProject\\src\\paymentProject\\Application\\Services\\Faces\\dlib_face_recognition_resnet_model_v1.dat");
        //var frame = new Mat();
       //** _capture.Retrieve(frame);
        //CvInvoke.Resize(frame, frame, new Size(frame.Width / 2, frame.Height / 2));
        var image = frame.ToImage<Bgr, byte>();
        //image._EqualizeHist();
        //await Task.Run(() => DetectAndRecognizeFaces(image));
        var data = image.Bytes;
        var dlibImage = new DlibDotNet.Array2D<BgrPixel>(image.Rows, image.Cols);
        for (int r = 0; r < image.Rows; r++)
        {
            for (int c = 0; c < image.Cols; c++)
            {
                var color = image[r, c];
                dlibImage[r][c] = new BgrPixel { Blue = (byte)color.Blue, Green = (byte)color.Green, Red = (byte)color.Red };
            }
        }
        var detector = Dlib.GetFrontalFaceDetector();
        var faces = detector.Operator(dlibImage);
        foreach (var face in faces)
        {
            var shape = _shapePredictor.Detect(dlibImage, face);

            using (var faceChip = Dlib.ExtractImageChip<RgbPixel>(dlibImage, Dlib.GetFaceChipDetails(shape, 150, 0.25)))
            {

                using (DlibDotNet.Matrix<RgbPixel>? matrix = new DlibDotNet.Matrix<RgbPixel>(faceChip))
                {
                    IEnumerable<DlibDotNet.Matrix<float>>? faceDescriptors = null;
                    do
                    {
                        faceDescriptors = _lossMetric.Operator(matrix, 1);
                        Task.Delay(100);
                    }
                    while (faceDescriptors == null);


                    //var faceDescriptors = _lossMetric.Operator(matrix, 1);

                    foreach (var faceDescriptor in faceDescriptors)
                    {
                        var descriptorArray = faceDescriptor.ToArray();
                        var match = FindMatch1(descriptorArray);

                        //var rect = new Rectangle(face.Left, face.Top, (int)face.Width, (int)face.Height);
                        //image.Draw(rect, new Bgr(Color.Green), 2);

                        if (match != null)
                        {
                            //_capture.Stop(); // Kamerayý durdur
                            //_capture.Dispose(); // Kamerayý serbest býrak
                            return match;

                            //var card = match.CardNumber;
                            //GetCard(match);
                            //image.Draw(name, new Point(face.Left, face.Top - 10), FontFace.HersheyComplex, 1, new Bgr(Color.Green));
                        }

                    }
                }
            }
        }
        return null;
    }
    public Card ProcessFrame1(Mat frame)
    {
        using (var image = frame.ToImage<Bgr, byte>())
        using (var dlibImage = new DlibDotNet.Array2D<BgrPixel>(image.Rows, image.Cols))
        {
            for (int r = 0; r < image.Rows; r++)
            {
                for (int c = 0; c < image.Cols; c++)
                {
                    var color = image[r, c];
                    dlibImage[r][c] = new BgrPixel { Blue = (byte)color.Blue, Green = (byte)color.Green, Red = (byte)color.Red };
                }
            }

            using (var detector = Dlib.GetFrontalFaceDetector())
            {
                var faces = detector.Operator(dlibImage);

                foreach (var face in faces)
                {
                    using (var shape = _shapePredictor.Detect(dlibImage, face))
                    using (var faceChip = Dlib.ExtractImageChip<RgbPixel>(dlibImage, Dlib.GetFaceChipDetails(shape, 150, 0.25)))
                    {
                        using (DlibDotNet.Matrix<RgbPixel>? matrix = new DlibDotNet.Matrix<RgbPixel>(faceChip))
                        {
                            //IEnumerable<DlibDotNet.Matrix<float>>? faceDescriptors = null;
                            //do
                            //{
                            //    faceDescriptors = _lossMetric.Operator(matrix, 1);
                            //    //GC.KeepAlive(matrix);
                            //    //Task.Delay(100);
                            //}
                            //while (faceDescriptors == null);


                            var faceDescriptors = _lossMetric.Operator(matrix, 1);

                            foreach (var faceDescriptor in faceDescriptors)
                            {
                                var descriptorArray = faceDescriptor.ToArray();
                                var match = FindMatch1(descriptorArray);

                                //var rect = new Rectangle(face.Left, face.Top, (int)face.Width, (int)face.Height);
                                //image.Draw(rect, new Bgr(Color.Green), 2);

                                if (match != null)
                                {
                                    //_capture.Stop(); // Kamerayý durdur
                                    //_capture.Dispose(); // Kamerayý serbest býrak
                                    return match;

                                    //var card = match.CardNumber;
                                    //GetCard(match);
                                    //image.Draw(name, new Point(face.Left, face.Top - 10), FontFace.HersheyComplex, 1, new Bgr(Color.Green));
                                }

                            }
                        }
                    }
                }
                return null;
            }
        }
        //_shapePredictor = ShapePredictor.Deserialize(@"C:\\Users\\Enes\\Desktop\\PaymentProject\\PaymentProject\\src\\paymentProject\\Application\\Services\\Faces\\shape_predictor_68_face_landmarks.dat");
        //_lossMetric = LossMetric.Deserialize(@"C:\\Users\\Enes\\Desktop\\PaymentProject\\PaymentProject\\src\\paymentProject\\Application\\Services\\Faces\\dlib_face_recognition_resnet_model_v1.dat");
        //var frame = new Mat();
        //_capture.Retrieve(frame);
        //CvInvoke.Resize(frame, frame, new Size(frame.Width / 2, frame.Height / 2));
        //var image = frame.ToImage<Bgr, byte>();
        //image._EqualizeHist();
        //await Task.Run(() => DetectAndRecognizeFaces(image));
        //var data = image.Bytes;
        //var dlibImage = new DlibDotNet.Array2D<BgrPixel>(image.Rows, image.Cols);
        //for (int r = 0; r < image.Rows; r++)
        //{
        //    for (int c = 0; c < image.Cols; c++)
        //    {
        //        var color = image[r, c];
        //        dlibImage[r][c] = new BgrPixel { Blue = (byte)color.Blue, Green = (byte)color.Green, Red = (byte)color.Red };
        //    }
        //}
        
        //var detector = Dlib.GetFrontalFaceDetector();
        //var faces = detector.Operator(dlibImage);
        //foreach (var face in faces)
        //{
        //    var shape = _shapePredictor.Detect(dlibImage, face);

        //    using (var faceChip = Dlib.ExtractImageChip<RgbPixel>(dlibImage, Dlib.GetFaceChipDetails(shape, 150, 0.25)))
        //    {

        //        using (DlibDotNet.Matrix<RgbPixel>? matrix = new DlibDotNet.Matrix<RgbPixel>(faceChip))
        //        {
        //            //IEnumerable<DlibDotNet.Matrix<float>>? faceDescriptors = null;
        //            //do
        //            //{
        //            //    faceDescriptors = _lossMetric.Operator(matrix, 1);
        //            //    //GC.KeepAlive(matrix);
        //            //    //Task.Delay(100);
        //            //}
        //            //while (faceDescriptors == null);


        //            var faceDescriptors = _lossMetric.Operator(matrix, 1);

        //            foreach (var faceDescriptor in faceDescriptors)
        //            {
        //                var descriptorArray = faceDescriptor.ToArray();
        //                var match = FindMatch1(descriptorArray);

        //                //var rect = new Rectangle(face.Left, face.Top, (int)face.Width, (int)face.Height);
        //                //image.Draw(rect, new Bgr(Color.Green), 2);

        //                if (match != null)
        //                {
        //                    _capture.Stop(); // Kamerayý durdur
        //                    _capture.Dispose(); // Kamerayý serbest býrak
        //                    return match;

        //                    //var card = match.CardNumber;
        //                    //GetCard(match);
        //                    //image.Draw(name, new Point(face.Left, face.Top - 10), FontFace.HersheyComplex, 1, new Bgr(Color.Green));
        //                }

        //            }
        //        }
        //    }
        //}
        //return null;
    }
    private Card FindMatch1(float[] faceDescriptor)
    {
        const float Tolerance = 0.6f; // Düþürülmüþ tolerance deðeri

        foreach (var knownFace in _knownFaces)
        {
            //var knownDescriptor = ByteArrayToFloatArray(knownFace.FaceEncoding);
            //var distance = CalculateEuclideanDistance(faceDescriptor, knownDescriptor);
            //if (distance < Tolerance)
            //{
            //    return knownFace;
            //}
            foreach (var encoding in knownFace.Faces)
            {

                var knownDescriptor = ByteArrayToFloatArray(encoding.FaceEncoding);

                var distance = CalculateEuclideanDistance(faceDescriptor, knownDescriptor);

                if (distance < Tolerance)
                {

                    return knownFace;
                }
            }
        }

        return null;
    }

    private float CalculateEuclideanDistance(float[] a, float[] b)
    {
        if (a.Length != b.Length)
            throw new ArgumentException("Array lengths must be equal.");

        float sum = 0.0f;
        for (int i = 0; i < a.Length; i++)
        {
            var diff = a[i] - b[i];
            sum += diff * diff;
        }

        return (float)Math.Sqrt(sum);
    }
    private float[] ByteArrayToFloatArray(byte[] byteArray)
    {
        float[] floatArray = new float[byteArray.Length / 4];
        Buffer.BlockCopy(byteArray, 0, floatArray, 0, byteArray.Length);
        return floatArray;
    }
    public Card GetCard(Card card)
    {

        if (card != null)
        {

            return card;
        }
        else
        {
            return null;
        }

    }
    //public CreatePaymentCommand GetCard1(CreatePaymentCommand command)
    //{
    //    command.CardNumber = GetCard().CardNumber;
    //    return command;
    //}
    //    public byte[] FileToImage()
    //    {
    //        return 
    //    }

    public List<float[]> ExtractFaceEncodings(Image<Bgr, byte> image)
    {
        var dlibImage = new DlibDotNet.Array2D<BgrPixel>(image.Rows, image.Cols);
        for (int r = 0; r < image.Rows; r++)
        {
            for (int c = 0; c < image.Cols; c++)
            {
                var color = image[r, c];
                dlibImage[r][c] = new BgrPixel { Blue = (byte)color.Blue, Green = (byte)color.Green, Red = (byte)color.Red };
            }
        }

        var detector = Dlib.GetFrontalFaceDetector();
        var faces = detector.Operator(dlibImage);
        var shapePredictor = ShapePredictor.Deserialize(@"C:\\Users\\Enes\\Desktop\\PaymentProject\\PaymentProject\\src\\paymentProject\\Application\\Services\\Faces\\shape_predictor_68_face_landmarks.dat");
        var faceRecognizer = LossMetric.Deserialize(@"C:\\Users\\Enes\\Desktop\\PaymentProject\\PaymentProject\\src\\paymentProject\\Application\\Services\\Faces\\dlib_face_recognition_resnet_model_v1.dat");

        var faceEncodings = new List<float[]>();
        foreach (var face in faces)
        {
            var shape = shapePredictor.Detect(dlibImage, face);
            using (var faceChip = Dlib.ExtractImageChip<RgbPixel>(dlibImage, Dlib.GetFaceChipDetails(shape, 150, 0.25)))
            using (var matrix = new DlibDotNet.Matrix<RgbPixel>(faceChip))
            {
                var faceDescriptor = faceRecognizer.Operator(matrix, 1).FirstOrDefault();
                if (faceDescriptor != null)
                {
                    faceEncodings.Add(faceDescriptor.ToArray());
                }
            }
        }

        return faceEncodings;
    }
    public async Task<byte[]> GenerateFaceEncoding(byte[] imageData)
    {
        using var ms = new MemoryStream(imageData);
        var img = Image.FromStream(ms);
        var bitmap = new Bitmap(img);
        var image = bitmap.ToImage<Bgr, byte>();


        var faceEncodings = ExtractFaceEncodings(image);
        if (faceEncodings.Count > 0)
        {
            return faceEncodings[0].SelectMany(BitConverter.GetBytes).ToArray();
        }
        return new byte[0];
    }
    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                if (_capture != null)
                {
                    _capture.ImageGrabbed -= ProcessFrameHandler;
                    _capture.Stop();
                    _capture.Dispose();
                    _capture = null;

                }
                
                _shapePredictor?.Dispose();
                _lossMetric?.Dispose();
            }
            _disposed = true;
        }
    }
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }


}
