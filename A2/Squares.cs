

// we need to define the function to take a single greater than 0 int which means that the area can only be square which might simplify things.


public class SquareArea
{
    // to protect the value and make sure it stays above 0 and we only have to error detect once we will make this parameter private
    private int m_Area;

    public SquareArea(int area)
    {
        if (area <= 0)
        {
            Console.WriteLine("Bad parameter for area detected");
            // we could write a silent catch like this
            //area = 1;
            // or we could throw an error, which is a more bulletproof standard approach
            throw new Exception("Bad input for parameter area detected. Area needs to be greater than 0");
        }
        m_Area = area;
    }

    public int CountTotalUniqueSquaresInArea()
    {
        // 2x2

        // [x][]
        // [][]
        
        // [][x]
        // [][]
        
        // [][]
        // [x][]
        
        // [][]
        // [][x]
        
        // [x][x]
        // [x][x]

        // based on the diagram a 2x2 area contains 5 total unique squares.
        // 4 1x1, 1 2x2 for a total of 5

        // 3x3

        // [x][x][]
        // [x][x][]
        // [][][]
        
        // [][x][x]
        // [][x][x]
        // [][][]
        
        // [][][]
        // [x][x][]
        // [x][x][]
        
        // [][][]
        // [][x][x]
        // [][x][x]
        
        // [x][x][x]
        // [x][x][x]
        // [x][x][x]

        // 9 1x1, 4 2x2, 1 3x3 for a total of 14

        // 4x4

        // to understand how this scales we need to visualize 4x4 as well to see how 2x2 and 3x3 squares fit in 4x4 areas

        // Let's do 2x2 first
        // [x][x][][]
        // [x][x][][]
        // [][][][]
        // [][][][]
        
        // [][x][x][]
        // [][x][x][]
        // [][][][]
        // [][][][]
        
        // [][][x][x]
        // [][][x][x]
        // [][][][]
        // [][][][]
        
        // [][][][]
        // [x][x][][]
        // [x][x][][]
        // [][][][]
        
        // [][][][]
        // [][x][x][]
        // [][x][x][]
        // [][][][]
        
        // [][][][]
        // [][][x][x]
        // [][][x][x]
        // [][][][]
        
        // [][][][]
        // [][][][]
        // [x][x][][]
        // [x][x][][]
        
        // [][][][]
        // [][][][]
        // [][x][x][]
        // [][x][x][]
        
        // [][][][]
        // [][][][]
        // [][][x][x]
        // [][][x][x]
        
        // now we will visualize 3x3

        // [x][x][x][]
        // [x][x][x][]
        // [x][x][x][]
        // [][][][]

        // [][x][x][x]
        // [][x][x][x]
        // [][x][x][x]
        // [][][][]

        // [][][][]
        // [x][x][x][]
        // [x][x][x][]
        // [x][x][x][]

        // [][][][]
        // [][x][x][x]
        // [][x][x][x]
        // [][x][x][x]

        // 4x4

        // [x][x][x][x]
        // [x][x][x][x]
        // [x][x][x][x]
        // [x][x][x][x]

        // 16 1x1, 9 2x2, 4 3x3, 1 4x4 for a total of 30



        // So there is a pattern here

        // 2x2
        //                4 1x1, 1 2x2 for a total of 5
        // 3x3
        //         9 1x1, 4 2x2, 1 3x3 for a total of 14
        // 4x4
        // 16 1x1, 9 2x2, 4 3x3, 1 4x4 for a total of 30

        // Each grid can contain the previous grid size's unique square count + it's own squared area?

        // 1x1 = 1
        // 2x2 = 1 + (2*2) = 5
        // 3x3 = 1 + (2*2) + (3*3) = 14
        // 4x4 = 1 + (2*2) + (3*3) + (4*4) = 30

        // so the function is something like count += area * area, area--;

        var count = 0;
        var area = m_Area;
        while (area > 0)
        {
            count += area * area;
            area--;
        }
        return count;
    }
}