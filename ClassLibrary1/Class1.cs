using NumericsVector = MathNet.Numerics.LinearAlgebra.Vector<double>;
using System;
using System.Collections.Generic;
using System.Numerics; 
using MathNet.Numerics.LinearAlgebra;
using MathNet.Symbolics;
using Expr = MathNet.Symbolics.SymbolicExpression;

namespace MathLibrary
{
    public static class ArithmeticOperations
    {
        public static double Add(double a, double b) => a + b;
        public static double Subtract(double a, double b) => a - b;
        public static double Multiply(double a, double b) => a * b;
        public static double Divide(double a, double b)
        {
            if (b == 0) throw new DivideByZeroException("Деление на ноль невозможно.");
            return a / b;
        }
    }

    public enum AngleUnit { Degrees, Radians }

    public static class Trigonometry
    {
        private static double ToRadians(double angle, AngleUnit unit) =>
            unit == AngleUnit.Degrees ? angle * Math.PI / 180.0 : angle;

        public static double Sin(double angle, AngleUnit unit) => Math.Sin(ToRadians(angle, unit));
        public static double Cos(double angle, AngleUnit unit) => Math.Cos(ToRadians(angle, unit));
        public static double Tan(double angle, AngleUnit unit) => Math.Tan(ToRadians(angle, unit));
    }

    public static class ExponentialLogarithmic
    {
        public static double Exp(double x) => Math.Exp(x);

        public static double Log(double x)
        {
            if (x <= 0) throw new ArgumentException("Логарифм определён только для положительных чисел.");
            return Math.Log(x);
        }

        public static double Log10(double x)
        {
            if (x <= 0) throw new ArgumentException("Логарифм по основанию 10 определён только для положительных чисел.");
            return Math.Log10(x);
        }
    }

    public static class ComplexOperations
    {
        public static Complex Add(Complex a, Complex b) => a + b;
        public static Complex Subtract(Complex a, Complex b) => a - b;
        public static Complex Multiply(Complex a, Complex b) => a * b;
        public static Complex Divide(Complex a, Complex b)
        {
            if (b == Complex.Zero) throw new DivideByZeroException("Деление на ноль невозможно.");
            return a / b;
        }

        public static double Magnitude(Complex a) => a.Magnitude;
        public static double Phase(Complex a) => a.Phase;
        public static Complex Conjugate(Complex a) => Complex.Conjugate(a);
    }

    public static class SymbolicCalculator
    {
    
        public static double EvaluateExpression(string expression, Dictionary<string, FloatingPoint> variables)
        {
            var expr = Expr.Parse(expression);
            var result = expr.Evaluate(variables);
         
            return result.RealValue;
        }
    }

    public static class Calculus
    {
       
        public static string Derivative(string expression, string variable)
        {
            var expr = Expr.Parse(expression);
            var diff = expr.Differentiate(variable);
          
            return diff.ToString();
        }

  
        public static string Integrate(string expression, string variable)
        {
           
            return "Интегрирование не реализовано";
        }
    }

    public static class NumeralSystems
    {
        public static string ConvertToBase(int number, int toBase)
        {
            if (toBase < 2 || toBase > 36) throw new ArgumentException("Основание системы счисления должно быть от 2 до 36.");
            return Convert.ToString(number, toBase).ToUpper();
        }

        public static int ConvertFromBase(string number, int fromBase)
        {
            if (fromBase < 2 || fromBase > 36) throw new ArgumentException("Основание системы счисления должно быть от 2 до 36.");
            return Convert.ToInt32(number, fromBase);
        }
    }

    public static class MatrixVectorOperations
    {
        public static Matrix<double> Add(Matrix<double> a, Matrix<double> b) => a + b;
        public static Matrix<double> Subtract(Matrix<double> a, Matrix<double> b) => a - b;
        public static Matrix<double> Multiply(Matrix<double> a, Matrix<double> b) => a * b;
        public static NumericsVector Multiply(Matrix<double> a, NumericsVector v) => a * v;

        public static Matrix<double> Transpose(Matrix<double> a) => a.Transpose();

        public static double Determinant(Matrix<double> a) => a.Determinant();

        public static Matrix<double> Inverse(Matrix<double> a) => a.Inverse();
    }

    public static class EquationSolver
    {
        public static double NewtonMethod(Func<double, double> f, Func<double, double> fPrime, double initialGuess, double tolerance = 1e-7, int maxIterations = 1000)
        {
            double x = initialGuess;
            for (int i = 0; i < maxIterations; i++)
            {
                double y = f(x);
                double yPrime = fPrime(x);

                if (Math.Abs(yPrime) < 1e-14)
                    throw new Exception("Производная близка к нулю, метод не сходится.");

                double xNew = x - y / yPrime;

                if (Math.Abs(xNew - x) < tolerance)
                    return xNew;

                x = xNew;
            }
            throw new Exception("Метод Ньютона не сошелся за заданное число итераций.");
        }
    }
}