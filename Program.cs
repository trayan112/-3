using System;

namespace FoodStory
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello! Welcome to my food story! 😊 (Здравей! Добре дошъл в моята история за храната!)");
            Console.WriteLine("Tell me what you want to eat today (Кажи ми какво ти се яде днес - пица, спагети, салата, супа, десерт):");
            string choice = Console.ReadLine().ToLower();

            if (choice == "pizza")
            {
                Console.WriteLine("You chose pizza! 🍕 (Ти избра пица! Представи си, че си в уютна пицария в Неапол и ароматът на прясно изпечено тесто изпълва въздуха.)");
            }
            else if (choice == "spaghetti")
            {
                Console.WriteLine("You chose spaghetti! 🍝 (Ти избра спагети! В италианска кухня се носи музика, а ти си готов да опиташ домашен сос болонезе!)");
            }
            else if (choice == "salad")
            {
                Console.WriteLine("You chose salad! 🥗 (Ти избра салата! Цветна салата с домати, краставици и сирене те очаква в лятна градина.)");
            }
            else if (choice == "soup")
            {
                Console.WriteLine("You chose soup! 🍲 (Ти избра супа! Гореща пилешка супа те топли в студен зимен ден.)");
            }
            else if (choice == "dessert")
            {
                Console.WriteLine("You chose dessert! 🍰 (Ти избра десерт! Парче шоколадова торта с малко кафе е перфектният завършек на деня!)");
            }
            else
            {
                Console.WriteLine("I don't know that food. 🤔 (Не познавам това ястие. Може би ще измислим ново заедно!)");
            }

            Console.WriteLine("\nThank you for joining the story! Press Enter to exit... (Благодаря, че участва в историята! Натисни Enter, за да излезеш...)");
            Console.ReadLine();
        }
    }
}

