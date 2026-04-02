using System;

namespace OopHomework
{

    class SafeArray 
    {
        private int[] _array; //Закритий одновимірний масив цілих чисел

        public SafeArray(int size) //Конструктор, який ініціалізує масив заданої довжини
        {
            _array = new int[size];
        }

        public int Length //Властивість для отримання довжини масиву(доступна тільки для читання)
        {
            get { return _array.Length; }
        }

        public int this[int index] 
        {
            get
            {
                if (index >= 0 && index < _array.Length)
                {
                    return _array[index];
                }
                else
                {
                    throw new IndexOutOfRangeException("Індекс виходить за межі масиву.");
                }
            }
            set 
            {
                if (index >= 0 && index < _array.Length)
                {
                    _array[index] = value;
                }
                else 
                {
                    Console.WriteLine($"[Помилка запису] Індекс {index} виходить за межі масиву. Значення не збереженно");
                }
            }
        }

    }

class Program 
    {
        static void Main(string[] args) 
        
        {
        SafeArray myArray = new SafeArray(5); //Створення екземпляру класу SafeArray з довжиною 5

            Console.WriteLine($"Довжина створеного масиву: {myArray.Length}");

            for (int i = 0; i < myArray.Length; i++) 
            {
                myArray[i] = (i + 1) * 10; //Заповнення масиву значеннями
            }

            Console.WriteLine($"Значення елемента за індексом 3: {myArray[3]}");

            Console.WriteLine("\nСпроба записати знаення за індексом 10:");
            myArray[10] = 999;

            Console.WriteLine("\nСпроба записати знаення за індексом -1:");
            int invalidValue = myArray[-1];

        }
    }

}