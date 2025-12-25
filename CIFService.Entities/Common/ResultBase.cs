using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIFService.Entities
{
    public class ResultBase
    {
        /// <summary>
        /// Mã lỗi
        /// </summary>
        public int Code { get; set; }
        /// <summary>
        /// Thông báo lỗi
        /// </summary>
        public string Message { get; set; }
        /// <summary>
        /// Mã CIF
        /// </summary>
        public List<string> CifCode { get; set; }
    }
}
