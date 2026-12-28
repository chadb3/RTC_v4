using RTC_v4;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ray_Tracer_Tests
{
    public class Matrix_Transformations_Tests
    {
        /// <summary>
        /// tests a transform * point = new point
        /// </summary>
        [Fact]
        public void Multiplying_by_a_translation_matrix()
        {
            Matrix transform = Matrix.Translation(5,-3,2);
            RTTuple point = RTTuple.point(-3, 4, 5);
            RTTuple answer = RTTuple.point(2, 1, 7);
            Assert.Equal(answer, transform * point);
        }

        /// <summary>
        /// tests inverse_transform * point = new point going in reverse (compared to above test)
        /// </summary>
        [Fact]
        public void Multiplying_by_the_inverse_of_a_translation_matrix()
        {
            Matrix transform = Matrix.Translation(5, -3, 2);
            Matrix inv = Matrix.Inverse(transform);
            RTTuple p = RTTuple.point(-3, 4, 5);
            RTTuple result = RTTuple.point(-8, 7, 3);
            Assert.Equal(result, inv * p);
        }

        /// <summary>
        /// Test shows that a translation * original_vector = original_vector 
        /// </summary>
        [Fact]
        public void Translation_does_not_affect_vectors()
        {
            Matrix transform = Matrix.Translation(5, -3, 2);
            RTTuple v = RTTuple.vector(-3, 4, 5);
            Assert.Equal(v, transform * v);
        }
    }
}
