using Android.Renderscripts;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace Calculator.ViewModel
{
    public class CalcViewModel:BindableObject
    {
        private long _n1;
        private long _n2;
        private string _result;
        private string _viewResult;
        private string _operation;
        public string Result
        {
            get => _result;
            set
            {
                _result = value;
                OnPropertyChanged();
            }
        }

        public string ViewResult
        {
            get => _viewResult;
            set
            {
                _viewResult = value;
                OnPropertyChanged();
            }
        }

        public ICommand NumberClick { get; }
         public CalcViewModel()
          {
                NumberClick = new Command<string>(OnNumberClick);
          }

        private void OnNumberClick(string num)
        {
            var n = int.Parse(num);
            if(_operation == null)
            {
                _n1 *= 10;
                _n1 += n;
                var a = (_n2 == 0) ? "" : _n2.ToString();
                ViewResult = $"{_n1}{_operation}{a}";
            }
            else
            {
                _n2 *= 10;
                _n2 += n;
                ViewResult = $"{_n1}{_operation}{_n2}";
            }
        }

    }
}
