using MefTest.Core;
using System.ComponentModel.Composition;

namespace MefTest.SampleServiceB
{
    [Export(typeof(IMessage))]
    public class SampleServiceB : IMessage
    {
        public string GetMsg()
        {
            return "SampleServiceB GetMsg(): HelloWorld!";
        }
    }
}