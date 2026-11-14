using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace Personal_Projects_Manager.Models;

[Table("Counter")]
public class Counter {

    [PrimaryKey]
    public int Id { get; set; }

    public int Next { get; set; }

}
