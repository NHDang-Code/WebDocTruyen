using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebDocTruyen.DTOs
{
    public class PhotoUploadResult
    {
        public string Url { get; set; } = null!;
        public string PublicId { get; set; } = null!;
    }
}