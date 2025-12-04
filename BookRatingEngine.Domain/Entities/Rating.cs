using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookRatingEngine.Domain.Entities
{
    public class Rating
    {
        public int ID { get; set; }

        public int BookID { get; set; }

        public string UserID { get; set; }

        public int Stars { get; set; }
    }
}
