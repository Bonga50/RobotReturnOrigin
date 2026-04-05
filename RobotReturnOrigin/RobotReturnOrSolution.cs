    using System;
using System.Collections.Generic;
using System.Text;

namespace RobotReturnOrigin
{
    internal class RobotReturnOrSolution
    {
        public bool JudgeCircle(string moves)
        {

            int hor = 0;
            int ver = 0;

            for (int i = 0; i < moves.Length; i++)
            {
                if (moves[i] =='U')
                {
                    ver++;
                }
                else if (moves[i] == 'D')
                {
                    ver--;
                }
                else if (moves[i] == 'L')
                {
                    hor--;
                }
                else if (moves[i] == 'R')
                {
                    hor++;
                }
                
            }

            return hor == 0 && ver == 0;

        }
    }
}
