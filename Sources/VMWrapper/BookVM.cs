using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Model;
using ToolKitMVVM_PocketBook;
using VMWrapper;

namespace ViewModelWrapper
{
    public class BookVM : BaseViewModel<Book>
    {
        public BookVM(Book model) : base(model) {}

        private string id;
        public string Id
        {
            get => Model.Id;
            private set => SetProperty(id, () => id = Model.Id, value);
        }

        private string title;
        public string Title
        {
            get => Model.Title;
            set => SetProperty(title, () => title = Model.Title, value);
        }

        private string status;
        public string Status
        {
            get => StatusConverter.ModelToString(Model.Status);
            set => SetProperty(status, () => { status = StatusConverter.ModelToString(Model.Status); }, value);
        }


        private string author;
        public string Author
        {
            get => Model.Authors.Count > 0 ? Model.Authors[0].Name : "Inconnu";
            set => SetProperty(author, () => { author = Model.Authors.Count > 0 ? Model.Authors[0].Name : "Inconnu"; }, value);
        }

        private string image;
        public string Image
        {
            get => Model.ImageSmall ?? "jjk";
            set => SetProperty(author, () => { image = Model.ImageSmall; }, value);
        }


        private float userRating;
        public float UserRating
        {
            get => Model.UserRating ?? 0;
            set => SetProperty(userRating, () => { userRating = UserRating; }, value);
        }

        //les attributs qui vont être utilisées et les attributs non modifiés avec un setter private
        //mettre des proprietés en plus, comme auteur dans book

    }
}
