using FluentBootstrapCore.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace FluentBootstrapCore.Components
{
    public class TableFooter : BootstrapComponent, ITableData
    {
        public IEnumerable<object>? Data { get; set; }

        public TableFooter() : base("tfoot")
        {
        }

        protected override void PreBuild()
        {
            if (Data?.Any() == true)
            {
                var tr = new TableRow();
                var index = 0;
                foreach (var item in Data)
                {
                    // The first cell of a footer row is a row header (th scope="row") like in the Bootstrap docs
                    var td = new TableData(index++ == 0)
                    {
                        Content = item
                    };
                    tr.AddChild(td);
                }
                AddChild(tr);
            }
            base.PreBuild();
        }
    }
}