using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace lesson_1
{
    public class car 
    {
        public int id
        {  get; set; }
        public string company
        { get; set; }
        public string color
        { get; set; }
        public int places
        { get; set; }
        public int yaer
        { get; set; }
        public bool rented
        { get; set; }


        public car(int id,string company, string color, int places, int yaer, bool rented)
        {
            this.id = id;
            this.company = company;
            this.color = color;
            this.places = places;
            this.yaer = yaer;
            this.rented = rented;
        }
        public  bool Rentedcar(car car)
        {
            if (car.rented)                    
             return true;                      
        }                                      
        public void Description()            
        {
            Console.WriteLine("רכב מחברת:" + company, "בצבע:" + color, "עם:" + places + "מקומות");
        }
        public void Bigcar()
        {
            int place=0;
            int bigid=0;
            if (places > place)
            {
                place=places;
                bigid=id;
            }
            Console.WriteLine(bigid);
        }
        public void  New()
        {
            int nyaer = 0;
            int nid = 0;
            if (yaer>nyaer)
                nid=id;

            Console.WriteLine(nid);

        }
        

    }
}
