using System.Windows.Input;

namespace Calculator.ViewModel
{
    public class CalcViewModel : BindableObject
    {
        private double _n1;
        private double _n2;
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
        public ICommand ClearAll { get; }
        public ICommand Delete { get; }
        public ICommand Insert { get; }
        public ICommand Answer { get; }
        public CalcViewModel()
        {
            NumberClick = new Command<string>(OnNumberClick);
            ClearAll = new Command(Clear);
            Delete = new Command(DeleteLast);
            Insert = new Command<string>(SetOperation);
            Answer = new Command(Calculate);
        }
        private void DeleteLast()
        {
            if (_operation == null)
            {
                _n1 /= 10;
                _n1 = Math.Floor(_n1);
            }
            else
            {
                if (_n2 == 0)
                {
                    _operation = null;
                    SetViewResponse();
                    return;
                }
                _n2 /= 10;
                _n2 = Math.Floor(_n2);
            }
            SetViewResponse();
        }
        private void Clear()
        {
            _n2 = 0;
            _n1 = 0;
            _operation = null;
            SetViewResponse();
        }
        private void OnNumberClick(string num)
        {
            var n = int.Parse(num);
            if (_operation == null)
            {
                _n1 *= 10;
                _n1 += n;
                var a = (_n2 == 0) ? "" : _n2.ToString();
            }
            else
            {
                _n2 *= 10;
                _n2 += n;
            }
            SetViewResponse();
        }
        private void SetViewResponse()
        {
            var a = (_n2 == 0) ? "" : _n2.ToString();
            var b = (_n1 == 0) ? "" : _n1.ToString();
            ViewResult = $"{b}{_operation}{a}";
        }
        private void SetOperation(string op)
        {
            _operation = op;
            SetViewResponse();
        }
        private void Calculate()
        {
            double res = 0;
            switch (_operation)
            {
                case "+":
                    res = _n1 + _n2;
                    break;
                case "-":
                    res = _n1 - _n2;
                    break;
                case "x":
                    res = _n1 * _n2;
                    break;
                case "/":
                    if (_n2 == 0)
                    {
                        Result = "Error";
                        return;
                    }
                    res = _n1 / _n2;
                    break;
            }
            _n1 = res;
            _n2 = 0;
            _operation = null;
            SetViewResponse();
        }
    }
}
