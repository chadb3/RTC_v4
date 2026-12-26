using RTC_v4;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

Console.WriteLine("Hello, World!");
test();
norm_test_point();
testing_dot();
basic_canvas_test();
loop_and_array_behavior_testing();
Canvas2();
ClampColor(0.5);
SameColorForEveryPixleTest();
TestInitilzeMatrix();
test_submatrix();
det_test();
quick_inv_test();
test_Matrix_mult_Tuple();
test_modified_identity_matrix_times_tuple();
quick_matrix_translation_test();

return 0;
static void test()
{
    Console.WriteLine("TEST!");
    Tuple<int, int> tuple = new Tuple<int, int>(1, 2);
    Console.WriteLine($"Tuple values: {tuple.Item1}, {tuple.Item2}");
    Console.WriteLine(Math.Pow(2, 9));
}

// Function designed to test what a normalized "point" looks like as the book says it is for vectors
// This is just a test to see if it is difference between a point.normalize and vector.normalize that have the same values (minus w=1 of the point)
// This test proves they are different.
static void norm_test_point()
{
    RTTuple test = RTTuple.point(5, 4, 5);
    RTTuple control = RTTuple.vector(5, 4, 5);
    Console.WriteLine($"test: {test.normalize()}");
    Console.WriteLine($"control: {control.normalize()}");
}
// quick teste to remember how to do left and right vals.
static void testing_dot()
{
    Console.WriteLine("Quick dot test!\n");
    RTTuple vec1 = RTTuple.vector(1, 2, 3);
    RTTuple vec2 = RTTuple.vector(2, 3, 4);
    Console.WriteLine(vec1.Zdot(vec2));
}

static void basic_canvas_test()
{
    Console.WriteLine("COLOR");
    Canvas c = new Canvas(5, 3);
    Console.WriteLine(c.CanvasImage[0, 0]);
    Console.Write(c.StringCanvasToPPM());
    Console.WriteLine("\n\nEnd canvas");
}

static void loop_and_array_behavior_testing()
{
    printl("\nArray and Loop testing");
    int[,] a = new int[22, 3];
    printl(a[0, 0].ToString());
    for(int i =0;i<22;i++)
    {
        for (int j = 0; j < 3; j++)
        {
            Console.Write($"{a[i, j]} ");
            //Console.Write($"{i},{j} ");
        }
        Console.WriteLine("\n");
    }
}

static void Canvas2()
{
    Console.WriteLine("------------");
    Canvas c = new Canvas(5, 3);
    var ppm = c.StringCanvasToPPM();
    RTTuple c1 = RTTuple.color(1.5, 0, 0);
    RTTuple c2 = RTTuple.color(0, 0.5, 0);
    RTTuple c3 = RTTuple.color(-0.5, 0, 1);
    c.WritePixle(c1, 0, 0);
    c.WritePixle(c2, 2, 1);
    c.WritePixle(c3, 4, 2);
    Console.WriteLine(c.StringCanvasToPPM());
    Console.WriteLine("------------");
}

static void printl(string msg)
{
    Console.WriteLine(msg);
}

static void ClampColor(double colorIn)
{
    // scale fraction value to 0-255
    double scaledColor = colorIn * 255;
    // round it, and using "AwayFromZero" to round up to 1
    double rounded = Math.Round(scaledColor, MidpointRounding.AwayFromZero);
    // clamp between 0 and 255 then I can cast to int
    // using clamp function rather then using nested min and max i used before
    int RoundedColor=(int)Math.Clamp(rounded, 0, 255);
    Console.WriteLine($"colorIn: {colorIn}\nrounded: {rounded}\nRoundedColor: {RoundedColor}");
}

static void SameColorForEveryPixleTest()
{
    Canvas c = new Canvas(10, 2);
    RTTuple oneColor = RTTuple.color(1, 0.8, 0.6);
    for (int y = 0; y < 2; y++)
    {
        for (int x = 0; x < 10; x++)
        {
            c.WritePixle(oneColor, x, y);
        }
    }
    Console.WriteLine($"\n\nsame color: {c.StringCanvasToPPM()}");
    Console.WriteLine("WritingFile");
    //c.CanvasToPPM("firstImage");
    //Confirmed the above works
    //it will output to RTC_v4 > RTC_v4 > bin > Debug > net10.0 
}

static void TestInitilzeMatrix()
{
    Matrix m = new Matrix(3, 2);
    Console.WriteLine("Matrix Test");
    Console.WriteLine(m.matrix[0, 0]);
    Console.WriteLine(m.matrix[1, 0]);
    Console.WriteLine(m.matrix[2, 0]);
    m[0, 0] = Math.PI;
    Console.WriteLine(m[0, 0]);
}

static void test_submatrix()
{
    Console.WriteLine("test_submatrix\n");
    Matrix A = new Matrix(new double[,] { { 1, 5, 0 }, { -3, 2, 7 }, { 0, 6, -3 } });
    Matrix B = Matrix.Submatrix(A, 0, 2);
    Console.WriteLine(A[1, 0]);
}
 
static void det_test()
{
    //Matrix A = new Matrix(new double[,] { { -2, -8, 3, 5 }, { -3, 1, 7, 3 }, { 1, 2, -9, 6 }, { -6, 7, 7, -9 } });
    Matrix A = new Matrix(new double[,] { { 1, 2, 6 }, { -5, 8, -4 }, { 2, 6, 4 } });
    Console.WriteLine("Det Test\n\n");
    Console.WriteLine(Matrix.Determinant(A));
}

static void quick_inv_test()
{
    Matrix A = new Matrix(new double[,] { { -5, 2, 6, -8 }, { 1, -5, 1, 8 }, { 7, 7, -6, -7 }, { 1, -3, 7, 4 } });
    Matrix B = Matrix.Inverse(A);
    Console.WriteLine(B[0,0]);
    Console.WriteLine(B[3, 3]);
}

static void test_Matrix_mult_Tuple()
{
    Console.WriteLine("Matrix x Tuple");
    Matrix A = new Matrix(new double[,] { { 1, 2, 3, 4 }, { 2, 4, 4, 2 }, { 8, 6, 4, 1 }, { 0, 0, 0, 1 } });
    RTTuple b = new RTTuple(1, 2, 3, 1);
    Console.WriteLine(A * b);
}

static void test_modified_identity_matrix_times_tuple()
{
    Console.WriteLine("Matrix x Tuple");
    Matrix A = Matrix.Identity();
    A[0, 0] = 5d;
    RTTuple b = new RTTuple(1, 2, 3, 1);
    RTTuple c = A * b;
    Console.Write(c);
}

static void quick_matrix_translation_test()
{
    Matrix transform = Matrix.Translation(5, -3, 2);
    RTTuple v = RTTuple.vector(-3, 4, 5);
    Console.WriteLine("Translation of Vector Test");
    Console.WriteLine(transform * v);
}