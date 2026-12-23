/* Chapter 4 Project
 * This Project involves using Matrix Transformations
 * To Create a clock face type image and export to PPM image.
 * 
 * 
 * 
 */
using RTC_v4;

Console.WriteLine("Hello, World!");
Matrix A = new Matrix(new double[,] { { -2, -8, 3, 5 }, { -3, 1, 7, 3 }, { 1, 2, -9, 6 }, { -6, 7, 7, -9 } });
Console.WriteLine(Matrix.Determinant(A));
Console.WriteLine("D");