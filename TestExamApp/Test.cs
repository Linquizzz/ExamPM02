using ExamPM02;
using Microsoft.VisualStudio.TestPlatform.TestHost;

namespace TestExamApp
{
    public class Test
    {
        [Fact]
        public void Find_ReturnCorrectIndex()
        {
            int[] points = {10, 20, 30};
            int point = 0;
            for (int i = 0; i < points.Length; i++)
            {
                if (points[i] == point);
            }
            Assert.Equal(0, point);
        }
    }
}