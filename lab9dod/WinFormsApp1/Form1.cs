using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public class Car
        {
            public string Brand { get; set; }
            public string Model { get; set; }
            public int HorsePower { get; set; } // 0Ц1000

            public Car(string brand, string model, int hp)
            {
                Brand = brand;
                Model = model;
                HorsePower = hp;
            }

            public override string ToString()
            {
                return $"{Brand} {Model} Ч {HorsePower} к.с.";
            }
        }

        public class Garage
        {
            private Car[] cars;
            public int Length;
            public int ErrorCode; // 0=OK, 1=≥ндекс, 2=некоректн≥ дан≥

            public Garage(int size)
            {
                cars = new Car[size];
                Length = size;
            }

            private bool IsValidIndex(int index)
            {
                return index >= 0 && index < Length;
            }

            public Car this[int index]
            {
                get
                {
                    if (!IsValidIndex(index))
                    {
                        ErrorCode = 1;
                        return null;
                    }

                    ErrorCode = 0;
                    return cars[index];
                }

                set
                {
                    if (!IsValidIndex(index))
                    {
                        ErrorCode = 1;
                        return;
                    }

                    // ѕерев≥рка коректност≥ даних
                    if (string.IsNullOrWhiteSpace(value.Brand) ||
                        string.IsNullOrWhiteSpace(value.Model) ||
                        value.HorsePower < 0 || value.HorsePower > 1000)
                    {
                        ErrorCode = 2;
                        return;
                    }

                    cars[index] = value;
                    ErrorCode = 0;
                }
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Garage garage = new Garage(5);

            string status = "";

            Car c1 = new Car("BMW", "M5", 625);
            Car c2 = new Car("Audi", "RS6", 600);
            Car c3 = new Car("Toyota", "Supra", 340);
            Car c4 = new Car("Mercedes", "", 700);         // помилка (модель порожн€)
            Car c5 = new Car("Honda", "Civic", 1500);      // помилка (horsepower > 1000)
            Car c6 = new Car("VW", "Golf R", 320);         // помилка (≥ндекс)

            // 1
            garage[0] = c1;
            status += PrintStatus(garage, c1);

            // 2
            garage[1] = c2;
            status += PrintStatus(garage, c2);

            // 3
            garage[2] = c3;
            status += PrintStatus(garage, c3);

            // 4 Ч некоректн≥ дан≥
            garage[3] = c4;
            status += PrintStatus(garage, c4);

            // 5 Ч потужн≥сть >1000
            garage[4] = c5;
            status += PrintStatus(garage, c5);

            // 6 Ч неправильний ≥ндекс
            garage[5] = c6;
            status += PrintStatus(garage, c6);

            label1.Text = status;

            // ¬ивести список доданих машин
            string list = "јвтомоб≥л≥ гаража:\n";

            for (int i = 0; i < garage.Length; i++)
            {
                if (garage[i] != null)
                    list += garage[i].ToString() + "\n";
            }

            label2.Text = list;
        }

        private string PrintStatus(Garage garage, Car c)
        {
            if (garage.ErrorCode == 0)
                return $"ƒодано: {c.Brand} {c.Model}\n";

            if (garage.ErrorCode == 1)
                return $"ѕќћ»Ћ ј: неправильний ≥ндекс дл€ {c.Brand} {c.Model}\n";

            if (garage.ErrorCode == 2)
                return $"ѕќћ»Ћ ј: некоректн≥ дан≥ дл€ {c.Brand} {c.Model}\n";

            return "";
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
