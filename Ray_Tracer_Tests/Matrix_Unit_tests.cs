using RTC_v4;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using Xunit.Sdk;

namespace Ray_Tracer_Tests
{
    public class Matrix_Unit_tests
    {

        [Fact]
        public void test_00_test_matrix_unit_tests()
        {
            Assert.Equal(0, 0);
        }

        [Fact]
        public void test_01_test_matrix_unit_tests()
        {
            Matrix m = new Matrix(3, 2);
            //Console.WriteLine("Matrix Test");
            //Console.WriteLine(m.matrix[0, 0]);
            //Console.WriteLine(m.matrix[1, 0]);
            //Console.WriteLine(m.matrix[2, 0]);
            Assert.Equal(0, m.matrix[0, 0]);
            for (int i = 0; i < m.height; i++)
            {
                for (int j = 0; j < m.width; j++)
                {
                    Assert.Equal(0, m.matrix[i, j]);
                }
            }
        }

        [Fact]
        public void Test_1_Constructing_and_Inspeting_a_4x4_Matrix()
        {
            double[,] mat = new double[,] { { 1, 2, 3, 4 }, { 5.5, 6.5, 7.5, 8.5 }, { 9, 10, 11, 12 }, { 13.5, 14.5, 15.5, 16.5 } };
            Matrix M = new Matrix(mat);
            Assert.Equal(1, M[0, 0]);
            Assert.Equal(4, M[0, 3]);
            Assert.Equal(5.5, M[1, 0]);
            Assert.Equal(7.5, M[1, 2]);
            Assert.Equal(11, M[2, 2]);
            Assert.Equal(13.5, M[3, 0]);
            Assert.Equal(15.5, M[3, 2]);
        }

        [Fact]
        public void Test_2_a_2x2_matrix_aught_to_be_representable()
        {
            double[,] mat = new double[,] { { -3, 5 }, { 1, -2 } };
            Matrix M = new Matrix(mat);
            Assert.Equal(-3, M[0, 0]);
            Assert.Equal(5, M[0, 1]);
            Assert.Equal(1, M[1, 0]);
            Assert.Equal(-2, M[1, 1]);
        }

        [Fact]
        public void Test_3_a_3x3_matrix_ought_to_e_representable()
        {
            double[,] mat = new double[,] { { -3, 5, 0 }, { 1, -2, -7 }, { 0, 1, 1 } };
            Matrix M = new Matrix(mat);
            Assert.Equal(-3, M[0, 0]);
            Assert.Equal(-2, M[1, 1]);
            Assert.Equal(1, M[2, 2]);
            Assert.Equal(5, M[0, 1]);
        }

        [Fact]
        public void Test_4_Matrix_equality_with_identical_matrices()
        {
            double[,] mat1 = new double[,] { { 1, 2, 3, 4 }, { 5, 6, 7, 8 }, { 9, 8, 7, 6 }, { 5, 4, 3, 2 } };
            double[,] mat2 = new double[,] { { 1, 2, 3, 4 }, { 5, 6, 7, 8 }, { 9, 8, 7, 6 }, { 5, 4, 3, 2 } };
            Matrix A = new Matrix(mat1);
            Matrix B = new Matrix(mat2);
            Assert.Equal(A, B);
        }

        [Fact]
        public void Test_5_Matrix_equality_with_different_matrices()
        {
            double[,] mat1 = new double[,] { { 1, 2, 3, 4 }, { 5, 6, 7, 8 }, { 9, 8, 7, 6 }, { 5, 4, 3, 2 } };
            double[,] mat2 = new double[,] { { 2, 3, 4, 5 }, { 6, 7, 8, 9 }, { 8, 7, 6, 5 }, { 4, 3, 2, 1 } };
            Matrix M1 = new Matrix(mat1);
            Matrix M2 = new Matrix(mat2);
            Assert.NotEqual(M1, M2);
        }

        [Fact]
        public void Test_6_AxB_is_the_following_4x4_matrix()
        {
            double[,] mat1 = new double[,] { { 1, 2, 3, 4 }, { 5, 6, 7, 8 }, { 9, 8, 7, 6 }, { 5, 4, 3, 2 } };
            double[,] mat2 = new double[,] { { -2, 1, 2, 3 }, { 3, 2, 1, -1 }, { 4, 3, 6, 5 }, { 1, 2, 7, 8 } };
            double[,] answer = new double[,] { { 20, 22, 50, 48 }, { 44, 54, 114, 108 }, { 40, 58, 110, 102 }, { 16, 26, 46, 42 } };
            Matrix M1 = new Matrix(mat1);
            Matrix M2 = new Matrix(mat2);
            Matrix Answer = new Matrix(answer);
            // Temp Not Equal to test helper function
            Assert.Equal(Answer, M1 * M2);
        }

        [Fact]
        public void Test_7_Multiplying_a_matrix_by_the_identity_matrix()
        {
            Matrix identiy_matrix = Matrix.Identity();
            Matrix A = new Matrix(new double[,] { { 0, 1, 2, 4 }, { 1, 2, 4, 8 }, { 2, 4, 8, 16 }, { 4, 8, 16, 32 } });
            Assert.Equal(A, A * identiy_matrix);
        }

        [Fact]
        public void test_8_transposing_a_matrix()
        {
            Matrix A = new Matrix(new double[,] { { 0, 9, 3, 0 }, { 9, 8, 0, 8 }, { 1, 8, 5, 3 }, { 0, 0, 5, 8 } });
            Matrix result = new Matrix(new double[,] { { 0, 9, 1, 0 }, { 9, 8, 8, 0 }, { 3, 0, 5, 5 }, { 0, 8, 3, 8 } });
            Assert.Equal(result, Matrix.Transpose(A));
        }

        [Fact]
        public void test_9_Calculating_the_determinant_ofa_2x2_matrix()
        {
            Matrix A = new Matrix(new double[,] { { 1, 5 }, { -3, 2 } });
            double ans = 17;
            Assert.Equal(ans, Matrix.Determinant(A));
        }

        [Fact]
        public void test_10_a_submatrix_of_a_3x3_matrix_is_a_2x2_matrix()
        {
            Matrix A = new Matrix(new double[,] { { 1, 5, 0 }, { -3, 2, 7 }, { 0, 6, -3 } });
            Matrix B = Matrix.Submatrix(A, 0, 2);
            Matrix answer = new Matrix(new double[,] { { -3, 2 }, { 0, 6 } });
            Assert.Equal(answer, B);
        }

        [Fact]
        public void test_11_a_submatrix_of_a_4x4_matrix_is_a_3x3_matrix()
        {
            Matrix A = new Matrix(new double[,] { { -6, 1, 1, 6 }, { -8, 5, 8, 6 }, { -1, 0, 8, 2 }, { -7, 1, -1, 1 } });
            Matrix B = Matrix.Submatrix(A, 2, 1);
            Matrix answer = new Matrix(new double[,] { { -6, 1, 6 }, { -8, 8, 6 }, { -7, -1, 1 } });
            Assert.Equal(answer, B);
        }
        [Fact]
        public void test_12_calculating_a_minor_of_a_3x3_matrix()
        {
            Matrix A = new Matrix(new double[,] { { 3, 5, 0 }, { 2, -1, -7 }, { 6, -1, 5 } });
            Matrix B = Matrix.Submatrix(A, 1, 0);
            double BDeterminant = Matrix.Determinant(B);
            Assert.Equal(25, BDeterminant);
            double AMinor = Matrix.Minor(A, 1, 0);
            Assert.Equal(25, AMinor);
        }

        [Fact]
        public void test_13_calculating_a_cofactor_of_a_3x3_matrix_a()
        {
            Matrix A = new Matrix(new double[,] { { 3, 5, 0 }, { 2, -1, -7 }, { 6, -1, 5 } });
            Assert.Equal(-12, Matrix.Minor(A, 0, 0));
            Assert.Equal(-12, Matrix.Cofactor(A, 0, 0));
            Assert.Equal(25, Matrix.Minor(A, 1, 0));
            Assert.Equal(-25, Matrix.Cofactor(A, 1, 0));
        }

        [Fact]
        public void test_14_calculating_the_determinant_of_a_3x3_matrix()
        {
            Matrix A = new Matrix(new double[,] { { 1, 2, 6 }, { -5, 8, -4 }, { 2, 6, 4 } });
            Assert.Equal(56, Matrix.Cofactor(A, 0, 0));
            Assert.Equal(12, Matrix.Cofactor(A, 0, 1));
            Assert.Equal(-46, Matrix.Cofactor(A, 0, 2));
            Assert.Equal(-196, Matrix.Determinant(A));
        }

        [Fact]
        public void test_15_calculating_the_determinant_of_a_4x4_matrix()
        {
            Matrix A = new Matrix(new double[,] { { -2, -8, 3, 5 }, { -3, 1, 7, 3 }, { 1, 2, -9, 6 }, { -6, 7, 7, -9 } });
            Assert.Equal(690, Matrix.Cofactor(A, 0, 0));
            Assert.Equal(447,Matrix.Cofactor(A,0, 1));
            Assert.Equal(210, Matrix.Cofactor(A, 0, 2));
            Assert.Equal(51, Matrix.Cofactor(A, 0, 3));
            Assert.Equal(-4071, Matrix.Determinant(A));
        }

        [Fact]
        public void test_16_Testing_an_invertible_matrix_for_invertibility()
        {
            Matrix A = new Matrix(new double[,] { { 6, 4, 4, 4 }, { 5, 5, 7, 6 }, { 4, -9, 3, -7 }, { 9, 1, 7, -6 } });
            Assert.Equal(-2120, Matrix.Determinant(A));
            // if the next line runs, then it doesn't fail!
            Matrix B = Matrix.Inverse(A);
        }

        [Fact]
        public void test_17_Testing_a_noninvertible_matrix_for_invertibility()
        {
            Matrix A = new Matrix(new double[,] { { -4, 2, -2, -3 }, { 9, 6, 2, 6 }, { 0, -5, 1, -5 }, { 0, 0, 0, 0 } });
            Assert.Equal(0, Matrix.Determinant(A));
            Assert.Throws<InvalidOperationException>(() => Matrix.Inverse(A));
        }

        [Fact]
        public void test_18_Calculating_the_inverse_of_a_matrix()
        {
            double ep = 0.00001d;
            Matrix A = new Matrix(new double[,] { { -5, 2, 6, -8 }, { 1, -5, 1, 8 }, { 7, 7, -6, -7 }, { 1, -3, 7, 4 } });
            Matrix B = Matrix.Inverse(A);
            Assert.Equal(532, Matrix.Determinant(A));
            Assert.Equal(-160, Matrix.Cofactor(A, 2, 3));
            // Note the below failed until i added the .0d to the lower fraction.
            Assert.Equal(-160 / 532.0d, B[3, 2]);
            //Assert.True(Math.Abs(-160 / 532 - B[3,2]) < 0.0001);
            Assert.Equal(105, Matrix.Cofactor(A, 3, 2));
            Assert.Equal(105 / 532.0d, B[2, 3]);
            //ok matrix test
            //Assert.Equal(0.21805d, B[0, 0]);
            Assert.True(Math.Abs(0.21805 - B[0, 0]) < 0.00001d);
            Assert.True(Math.Abs(0.45113 - B[0, 1]) < 0.00001d);
            Assert.True(Math.Abs(0.24060 - B[0, 2]) < ep);
            Assert.True(Math.Abs(-0.04511 - B[0, 3]) < ep);
            // I'll just pick a couple "random" indexes to test...
            Assert.True(Math.Abs(-0.05263 - B[2, 2]) < ep);
            Assert.True(Math.Abs(0.30639 - B[3, 3]) < ep);
        }

        [Fact]
        public void test_19_Calculating_the_inverse_of_another_matrix()
        {
            Matrix A = new Matrix(new double[,] { { 8, -5, 9, 2 }, { 7, 5, 6, 1 }, { -6, 0, 9, 6 }, { -3, 0, -9, -4 } });
            Matrix B = Matrix.Inverse(A);
            Matrix result = new Matrix(new double[,] { 
                { -.15385d, -.15385d, -.28205d, -.53846d }, 
                { -0.07692d, 0.12308d, 0.02564d, 0.03077d }, 
                { 0.35897d, 0.35897d, 0.43590d, 0.92308d }, 
                { -.69231d, -.69231d, -.76923d, -1.92308d } });
            Assert.Equal(result, B);
        }

        [Fact]
        public void test_20_Calculating_the_inverse_of_a_3rd_matrix()
        {
            Matrix A = new Matrix(new double[,] { { 9, 3, 0, 9 }, { -5, -2, -6, -3 }, { -4, 9, 6, 4 }, { -7, 6, 6, 2 } });
            Matrix B = Matrix.Inverse(A);
            Matrix results = new Matrix(new double[,] {
                {-0.04074d,-0.07778d,0.14444d,-0.22222 },
                {-0.07778d,0.03333d,0.36667d,-0.33333d },
                {-0.02901d,-0.14630d,-0.10926d,0.12963d },
                {0.17778d,0.06667d,-0.26667d,0.33333d } });
            Assert.Equal(results, B);
        }

        [Fact]
        public void test_21_Multiplying_a_product_by_its_inverse()
        {
            Matrix A = new Matrix(new double[,] { { 3, -9, 7, 3 }, { 3, -8, 2, -9 }, { -4, 4, 4, 1 }, { -6, 5, -1, 1 } });
            Matrix B = new Matrix(new double[,] { { 8, 2, 2, 2 }, { 3, -1, 7, 0 }, { 7, 0, 5, 4 }, { 6, -2, 0, 5 } });
            Matrix C = A * B;
            Assert.Equal(C * Matrix.Inverse(B), A);
        }

        /// <summary>
        /// Test asserts that the inverse of an identity matrix is the identity matrix.
        /// </summary>
        [Fact]
        public void test_22_putting_it_together_01_invert_identity_matrix()
        {
            Matrix A = Matrix.Identity();
            Matrix B = Matrix.Inverse(A);
            Matrix Result = Matrix.Identity();
            Assert.Equal(Result, B);
        }

        /// <summary>
        /// Asserts that a Matrix * its inverse is the identity matrix.
        /// </summary>
        [Fact]
        public void test_23_putting_it_together_02_multiply_a_matrix_by_inverse()
        {
            // A is a known invertible matrix from above examples.
            Matrix A = new Matrix(new double[,] { { 9, 3, 0, 9 }, { -5, -2, -6, -3 }, { -4, 9, 6, 4 }, { -7, 6, 6, 2 } });
            Matrix B = Matrix.Inverse(A);
            Matrix result = Matrix.Identity();
            Assert.Equal(result, A * B);
        }
        /// <summary>
        /// tests the inverse of the transpose and the transpose of the inverse.
        /// Asserts that (inv(transpose(A))) == transpose(inv(A))
        /// </summary>
        [Fact]
        public void test_24_putting_it_together_03_difference_between_inverse_and_transpose()
        {
            Matrix A = new Matrix(new double[,] { { 9, 3, 0, 9 }, { -5, -2, -6, -3 }, { -4, 9, 6, 4 }, { -7, 6, 6, 2 } });
            Assert.Equal(Matrix.Inverse(Matrix.Transpose(A)), Matrix.Transpose(Matrix.Inverse(A)));
        }

        /// <summary>
        /// skipped test, and I didn't have the functionality for Matrix x RTTuple.
        /// Added later. no other tests need this until the very end. 
        /// </summary>
        [Fact]
        public void accidentally_skipped_test_A_matrix_multiplied_by_a_tuple()
        {
            Matrix A = new Matrix(new double[,] { { 1, 2, 3, 4 }, { 2, 4, 4, 2 }, { 8, 6, 4, 1 }, { 0, 0, 0, 1 } });
            RTTuple b = new RTTuple(1, 2, 3, 1);
            Assert.Equal(new RTTuple(18, 24, 33, 1), A * b);
        }

        /// <summary>
        ///  book asks a what if question
        ///  if a Identity Matrix x Tuple = Tuple
        ///  then what if you change one value of the Identity Matrix?
        ///  then it will get multiplied by that value on that row.
        ///  I change [0,0] from 1 to 5 and the tuple's "x" gets multiplied by 5
        /// </summary>
        [Fact]
        public void test_25_putting_it_together_04_multiply_changed_id_matrix_by_a_tuple()
        {
            Matrix A = Matrix.Identity();
            RTTuple b = new RTTuple(1, 2, 3, 1);
            A[0,0] = 5;
            RTTuple result = new RTTuple(5, 2, 3, 1);
            Assert.NotEqual(b, A * b);
            Assert.Equal(result, A * b);
            // also skipped by accident so I am testing it here.
            // Asserts that a Identity Matrix x Tuple = Tuple
            Assert.Equal(result, Matrix.Identity() * result);
        }

     
    }
}
