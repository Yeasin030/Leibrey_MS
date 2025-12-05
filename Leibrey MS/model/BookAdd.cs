using System;
using System.Collections.Generic;
using System.Text;

namespace Leibrey_MS.model
{
    partial class BookAdd: CommonProp 
    {
        public int Id { get; set; }
        public string BookName { get; set; }
        public string  WriteName{ get; set; }
        public string Cetagury { get; set; }
        public string Tags { get; set; }
        public string BookPages { get; set; }


    }
}
