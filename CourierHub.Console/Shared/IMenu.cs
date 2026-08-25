using CourierHub.InPost;
using System;
using System.Collections.Generic;
using System.Text;

namespace CourierHub.Console.Shared;

public interface IMenu
{
    abstract static Task RunMenuAsync(InPostCourierProvider provider);
}