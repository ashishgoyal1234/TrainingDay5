namespace ConsoleAppConstructorEndEnum.Domain
{
    class Rectangle
    {

        private readonly int _width;
        private readonly int _height;
        
        private string _color;
        private BorderStyleOptions _borderStyle;

        private const int _upperBound = 100;
        private const int _lowerBound = 1;

        public Rectangle(int width, int height, string color)
        {
            _width = SanitizeDimension(width);
            _height = SanitizeDimension(height);
            _color = SanitizeColor (color);

        }

        public Rectangle(int width, int height, string color, BorderStyleOptions borderStyle)
        {
            _width = SanitizeDimension(width);
            _height = SanitizeDimension(height);
            _color = SanitizeColor(color);
            _borderStyle = borderStyle; 

        }

        private string SanitizeColor(string color)
        {
            if 
                (color == "red" || color == "green" || color == "blue") { 
            return color;
        }
            return "green";
        }

        private int SanitizeDimension(int dimension)
        {

            if (dimension < _lowerBound)
                return 1;

            if (dimension > _upperBound)//Magic number
                return 100;

            return dimension;
        }


        public int Width
        {
            get { return _width; }
        }

        public int Height
        {
            get
            {
                return _height;
            }
        }

        public BorderStyleOptions borderStyle
        {
            get
            {
                return _borderStyle;
            }
        }

        public string Color
        {
            set
            {

                if (value == "red" || 
                    value == "blue" ||
                    value == "green")
                    _color = value;
                else

                    _color = "green";
            }
            get { return _color; }
        }


        public int Area
        {
            get { 
             return _width * _height;
            }
        }

        public int CalculateArea()
        {

            return _width * _height;
        }

    }
}
