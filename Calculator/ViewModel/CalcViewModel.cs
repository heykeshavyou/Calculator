using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace Calculator.ViewModel
{
    public class CalcViewModel:BindableObject
    {
       public ICommand NumberClick { get; }
         public CalcViewModel()
          {
                NumberClick = new Command<string>(OnNumberClick);
          }

        private void OnNumberClick(string num)
        {
            var n = int.Parse(num);
        }

    }
}
