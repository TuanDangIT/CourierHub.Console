using CourierHub.InPost;
using System;
using System.Collections.Generic;
using System.Text;

namespace CourierHub.Console.Shared;

public interface IAction
{
    abstract static Task RunActionAsync(InPostCourierProvider provider);
}