using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Model;
using ToolKitMVVM_PocketBook;

namespace ViewModelWrapper
{
    public class BookVM : BaseViewModel<Book>
    {

        public string title
        {
            get { return this.Model.Title; }
            set { this.Model.Title = value; }
        }

        //les attributs qui vont être utilisées et les attributs non modifiés avec un setter private
        //mettre des proprietés en plus, comme auteur dans book

    }
}
