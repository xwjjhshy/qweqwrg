using System;
using System.Reflection.Emit;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    // Абстрактний клас Animal
    public abstract class Animal
    {
        // Властивість Name з інкапсуляцією
        public string Name { get; set; }

        // Конструктор
        public Animal(string name)
        {
            Name = name;
            Form1.sumText += $"Створено тварину: {Name}\r\n";
        }

        // Абстрактний метод: кожна тварина видає свій звук
        public abstract void MakeSound();

        // Віртуальний метод: рух тварини (може перевизначатись)
        public virtual void Move()
        {
            Form1.sumText += $"{Name} рухається.\r\n";
        }
    }

    // Наслідування: Dog від Animal
    public class Dog : Animal
    {
        public Dog(string name) : base(name) { }

        // Перевизначення абстрактного методу
        public override void MakeSound()
        {
            Form1.sumText += $"{Name} каже: Гав-гав!\r\n";
        }

        // Перевизначення віртуального методу
        public override void Move()
        {
            Form1.sumText += $"{Name} бігає швидко!\r\n";
        }

        // Метод, специфічний для Dog
        public void Fetch()
        {
            Form1.sumText += $"{Name} приносить м'яч.\r\n";
        }
    }

    // Наслідування: Cat від Animal
    public class Cat : Animal
    {
        public Cat(string name) : base(name) { }

        public override void MakeSound()
        {
            Form1.sumText += $"{Name} каже: Мяу-мяу!\r\n";
        }

        public override void Move()
        {
            Form1.sumText += $"{Name} крадькома рухається.\r\n";
        }
    }


    public partial class Form1 : Form
    {
        // Змінні для збереження тексту
        public static string sumText = "";
        public static string planText = "";
        public Form1()
        {
            InitializeComponent();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // План роботи
            planText = "План роботи:\r\n";
            sumText = "Результат виконання:\r\n";

            int step = 1;

            planText += $"{step}. Створення тварин (Dog та Cat)\r\n"; step++;

            // Створення екземплярів
            Dog dog = new Dog("Шарік");
            Cat cat = new Cat("Мурчик");

            planText += $"{step}. Виклик методів MakeSound() для обох тварин\r\n"; step++;
            dog.MakeSound();
            cat.MakeSound();

            planText += $"{step}. Виклик методів Move() для обох тварин\r\n"; step++;
            dog.Move();
            cat.Move();

            planText += $"{step}. Виклик специфічного методу Fetch() для собаки\r\n"; step++;
            dog.Fetch();

            // Відображення результатів на формі
            label1.Text = planText;
            label2.Text = sumText;

        }
        private void Form1_Load(object sender, EventArgs e)
        {
            // порожній метод, щоб не було помилки
        }


        private void button2_Click(object sender, EventArgs e)
        {
            // Закриття програми
            Close();
        }
    }
}
