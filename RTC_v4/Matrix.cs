using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text;

namespace RTC_v4
{
    public class Matrix
    {
        /// <summary>
        /// Matrix height
        /// </summary>
        public int height { get; }
        /// <summary>
        /// Matrix width
        /// </summary>
        public int width { get; }
        /// <summary>
        /// stores the matrix itself
        /// usually square 4x4 or less
        /// or 4x1 (vertical column)
        /// </summary>
        public double[,] matrix { get; }
        /// <summary>
        /// Matrix Constructor - This one sets the height and width to set the values
        /// of the matrix "later".
        /// </summary>
        /// <param name="height">height - number of rows</param>
        /// <param name="width">width - number of cols</param>
        public Matrix(int height, int width)
        {
            this.height = height;
            this.width = width;
            matrix = new double[height, width];
        }
        /// <summary>
        /// Matrix Constructor - takes in a double[,] {{1,2,3},{3,2,1},{1,2,3}} directly 
        /// and sets matrix = to it.
        /// </summary>
        /// <param name="matrixIn">takes in a double[,] {{1,2,3},{3,2,1},{1,2,3}}</param>
        public Matrix(double[,] matrixIn)
        {
            matrix = matrixIn;
            this.height = matrixIn.GetLength(0);
            this.width = matrixIn.GetLength(1);
        }

        /// <summary>
        /// This should make my class addressable like a 2d array
        /// </summary>
        /// <param name="heightIn"></param>
        /// <param name="widthIn"></param>
        /// <returns></returns>
        public double this[int heightIn, int widthIn]
        {
            get => matrix[heightIn, widthIn];
            set => matrix[heightIn, widthIn] = value;
        }



        /// <summary>
        /// Returns a new 4x4 Identity Matrix
        /// </summary>
        /// <returns>Returns a new 4x4 Identity Matrix: A Matrix with ones across the diagnal starting from top left.</returns>
        public static Matrix Identity()
        {
            return new Matrix(new double[,] { { 1, 0, 0, 0 }, { 0, 1, 0, 0 }, { 0, 0, 1, 0 }, { 0, 0, 0, 1 } });
        }
        /// <summary>
        /// Made to test if Matrix height and widith are equal
        /// used 1 time so far to make a function look nicer.
        /// </summary>
        /// <param name="lMatrix"></param>
        /// <param name="rMatrix"></param>
        /// <returns>true or false</returns>
        private static bool _TestMatrixHeightWidth(Matrix lMatrix, Matrix rMatrix)
        {
            if (lMatrix.height == rMatrix.height && lMatrix.width == rMatrix.width)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="MatrixIn"></param>
        /// <returns></returns>
        public static Matrix Transpose(Matrix MatrixIn)
        {
            Matrix ret = new Matrix(MatrixIn.width, MatrixIn.height);
            for (int i = 0; i < MatrixIn.height; i++)
            {
                for (int j = 0; j < MatrixIn.width; j++)
                {
                    ret[j, i] = MatrixIn[i, j];
                }
            }
            return ret;
        }

        /// <summary>
        /// Returns the determinant of a square matrix (2x2,3x3,4x4)
        /// </summary>
        /// <param name="MatA">Square Matrix Input</param>
        /// <returns>returns a double representing the matrix determinant if it 0 it is not invertable</returns>
        public static double Determinant(Matrix MatA)
        {
            double ret = 0.0d;
            if (MatA.height == 2 && MatA.width==2)
            {
                ret = MatA[0, 0] * MatA[1, 1] - MatA[0, 1] * MatA[1, 0];
            }
            else
            {
                for (int col = 0; col < MatA.width; col++)
                {
                    ret += MatA[0,col] * Cofactor(MatA, 0,col);
                    //Console.WriteLine(ret);
                }
            } 
            return ret;
        }

        /// <summary>
        /// submatrix of a 4x4 should return 3x3
        /// submatrix of a 3x3 should return 2x2
        /// The Row and Col listed are excluded.
        /// </summary>
        /// <param name="MatrixA"></param>
        /// <param name="row"></param>
        /// <param name="col"></param>
        /// <returns>A new matrix reduced in dimensions and with the listed row and col removed/ignored</returns>
        public static Matrix Submatrix(Matrix MatrixA, int row, int col)
        {
            Matrix ret = new Matrix(MatrixA.width - 1, MatrixA.height - 1);
            int x_index = 0, y_index = 0;
            // Still need to loop through the whole original matrix;
            // but need to skip the listed row and col
            // Note 1: whole row is skipped. if i == row then nothing in the loop matters. x
            // Note 2: skips 1 index of the col unless it is on the skipped row.
            //
            for (int i = 0; i < MatrixA.width; i++)
            {

                for (int j = 0; j < MatrixA.height; j++)
                {
                    // if this is hit both i and j are not skipped.
                    if (i != row && j != col)
                    {
                        // Debug print
                        // Console.WriteLine($"y: {y_index} - x: {x_index} = {MatrixA[i,j]}");
                        ret[y_index, x_index] = MatrixA[i, j];
                    }
                    //if not on the col then increase the index
                    // note this is after it gets set above
                    if (j != col)
                    {
                        x_index++;
                    }
                }
                // if not on the skip row increase the index
                if (i != row)
                {
                    y_index += 1;
                }
                //outside the loop - reset this index
                x_index = 0;
            }
            return ret;
        }

        /// <summary>
        /// minor: Computes the determinant of the input matrix (3x3)
        /// </summary>
        /// <param name="MatrixIn">Input: A 3x3 Matrix -> submatrix -> determinant</param>
        /// <param name="row">row to exclude</param>
        /// <param name="col">col to exclude</param>
        /// <returns>A double - the determinant - of the input matrix (with the listed row and col removed)</returns>
        public static double Minor(Matrix MatrixIn, int row, int col)
        {
            double ret = 0.0d;
            Matrix B = Matrix.Submatrix(MatrixIn, row, col);
            ret = Matrix.Determinant(B);
            return ret;
        }
        /// <summary>
        /// This returns the "Minor" with the sign fipped depending on the 
        /// position of the input row and col
        /// if((row+col)==even then return the minor as is
        /// else we negate it (the minor)
        /// </summary>
        /// <param name="MatrixIn">Matrix in</param>
        /// <param name="row">row to exclude</param>
        /// <param name="col">col to exclude</param>
        /// <returns>returns a double</returns>
        public static double Cofactor(Matrix MatrixIn, int row, int col)
        {
            double ret = 0.0d;
            if ((row + col) % 2 == 0)
            {
                ret = Minor(MatrixIn, row, col);
            }
            else
            {
                ret = Minor(MatrixIn, row, col) * -1;
            } 
            return ret;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="MatrixIn">Takes in a Matrix to be inverted</param>
        /// <returns>the Inverted Matrix M2</returns>
        /// <exception cref="InvalidOperationException">if this is hit something is really wrong</exception>
        public static Matrix Inverse(Matrix MatrixIn)
        {
            double c = 0.0d;
            if (Math.Abs(Determinant(MatrixIn)) < 0.00001)
            {
                Console.WriteLine("ERROR!!! - Matrix Not Invertable Error");
                Console.WriteLine("Check Matrix.Inverse(MatrixIn)");
                throw new InvalidOperationException("Inverse Not possible!");
            }
            Matrix M2 = new Matrix(MatrixIn.height, MatrixIn.width);
            for (int i = 0; i < MatrixIn.height; i++)
            {
                for (int j = 0; j < MatrixIn.width; j++)
                {
                    c=Cofactor(MatrixIn, i,j);
                    M2[j,i] = c / Determinant(MatrixIn);
                }
            }
            return M2;
        }

        /// <summary>
        /// The Translation Matrix
        /// === Does Not Work On Vectors ===
        /// </summary>
        /// <param name="x">[0,3] = x - value</param>
        /// <param name="y">[1,3] = y - value</param>
        /// <param name="z">[2,3] = z - value</param>
        /// <returns>Returns a Translation Matrix</returns>
        public static Matrix Translation(double x, double y, double z)
        {
            Matrix ret = Matrix.Identity();
            ret[0, 3] = x;
            ret[1, 3] = y;
            ret[2,3] = z;
            return ret;
        }

        /// <summary>
        /// The Scaling Matrix
        /// allows you to scale an object
        /// </summary>
        /// <param name="x">[0,0] = x</param>
        /// <param name="y">[1,1] = y</param>
        /// <param name="z">[2,2] = z</param>
        /// <returns>Returns the Scaling Matrix based of x,y,z inputs</returns>
        public static Matrix Scaling(double x, double y, double z)
        {
            Matrix ret = Matrix.Identity();
            ret[0, 0] = x;
            ret[1, 1] = y;
            ret[2,2] = z;
            return ret;
        }

        /// <summary>
        /// Multiplies two matrices, producing a new matrix that represents
        /// the combined transformation.
        ///
        /// The left matrix column count must equal the right matrix row count.
        /// </summary>
        /// <param name="lMatrix">The left matrix</param>
        /// <param name="rMatrix">The right matrix</param>
        /// <returns>A new matrix containing the multiplication result.</returns>
        public static Matrix operator *(Matrix lMatrix, Matrix rMatrix)
        {
            // ret matrix needs to be the same as the r matrix if their dimensions match (l.columns==r.rows)
            Matrix RetMatrix = new Matrix(lMatrix.height, lMatrix.width);
            if (lMatrix.width == rMatrix.height && rMatrix.height == 4) // old testing: if (lMatrix.height == rMatrix.width && rMatrix.width == 4)
            {
                for (int row = 0; row < rMatrix.height; row++) //was lmatrix
                {
                    for (int col = 0; col < rMatrix.width; col++) //was lmatrix
                    {
                        RetMatrix[row, col] = lMatrix[row, 0] * rMatrix[0, col] + lMatrix[row, 1] * rMatrix[1, col] + lMatrix[row, 2] * rMatrix[2, col] + lMatrix[row, 3] * rMatrix[3, col];
                    }
                }
            }
            return RetMatrix;
        }

        public static RTTuple operator *(Matrix lMatrix, RTTuple rTuple)
        {
            RTTuple ret;
            Matrix TupletoMatrix = new Matrix(new double[,] { { rTuple.x }, { rTuple.y }, { rTuple.z }, { rTuple.w } });
            Matrix MultResult = lMatrix * TupletoMatrix;
            ret = new RTTuple(MultResult[0, 0], MultResult[1, 0], MultResult[2, 0], MultResult[3, 0]);
            return ret;
        }

        /// <summary>
        /// * summary was ai generated *
        /// * asked ai for another way to write the following "if (!(Math.Abs(lMatrix[i, j] - rMatrix[i, j]) <= 0.00001))" as it was ugly *
        /// Determines whether two matrices have the same dimensions and element-wise values within an absolute
        /// tolerance of 1e-5.
        /// </summary>
        /// <remarks>Comparison uses an absolute tolerance of 1e-5 for element equality;</remarks>
        /// <param name="lMatrix">Left-hand matrix to compare.</param>
        /// <param name="rMatrix">Right-hand matrix to compare.</param>
        /// <returns>true if matrices have identical dimensions and all corresponding elements differ by at most 1e-5; otherwise
        /// false.</returns>
        public static bool operator ==(Matrix lMatrix, Matrix rMatrix)
        {
            if(_TestMatrixHeightWidth(lMatrix,rMatrix))
            {
                for (int i = 0; i < lMatrix.height; i++)
                {
                    for (int j = 0; j < rMatrix.width; j++)
                    {
                        if (Math.Abs(lMatrix[i, j] - rMatrix[i, j]) > 0.00001)
                        {
                            //lMatrix[i,j]!=rMatrix[i,j]
                            //Math.abs(lMatrix[i,j]-rMatrix[i,j])<=0.00001
                            return false;
                        }
                    }
                }
                return true;
            }
            return false;
        }

        /// <summary>
        /// Tests if 2 Matrices are not equal 
        /// </summary>
        /// <param name="lMatrix">The left matrix</param>
        /// <param name="rMatrix">The right matrix</param>
        /// <returns>True or False depending on if the matrices are not equal or not.</returns>
        public static bool operator !=(Matrix lMatrix, Matrix rMatrix)
        {
            return !(lMatrix == rMatrix);
        }

        /// <summary>
        /// The .Equals version of ==
        /// </summary>
        /// <param name="obj"></param>
        /// <returns>True of False depending on Matrix equality</returns>
        public override bool Equals(object? obj)
        {
            if(obj is Matrix other)
            {
                return this == other;
            }
            return false;
        }

        /// <summary>
        /// * Implimented to silence warnings *
        /// * AI generated documentation *
        /// * Asked AI for assistence *
        /// Returns a hash code for the current instance using the base class implementation.
        /// </summary>
        /// <remarks>Relies on the base class implementation. Equal objects must return the same hash
        /// code; the value is not guaranteed to remain the same across process executions.</remarks>
        /// <returns>A 32-bit signed integer hash code for the current instance.</returns>
        public override int GetHashCode()
        {
            return HashCode.Combine(matrix.GetLength(0), matrix.GetLength(1));
            //return base.GetHashCode();
        }
    }
}
