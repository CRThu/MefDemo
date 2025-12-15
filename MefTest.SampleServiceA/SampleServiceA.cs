using MefTest.Core;
using System.ComponentModel.Composition;

namespace MefTest.SampleServiceA
{
    [Export(typeof(IMessage))]
    public class SampleServiceA : IMessage
    {
        public string GetMsg()
        {
            return "SampleServiceA GetMsg(): HelloWorld!";
        }
    }
}