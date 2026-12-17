using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DartsApi;

public class Darts
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Birth_Date { get; set; } = string.Empty;
    public int World_Ch_Won { get; set; }
    public string Profile_Url { get; set; } = string.Empty;
    public string Image_Url { get; set; } = string.Empty;
}
