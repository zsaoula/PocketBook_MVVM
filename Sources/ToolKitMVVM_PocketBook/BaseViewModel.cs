namespace ToolKitMVVM_PocketBook
{
    public class BaseViewModel<TModel> : ObservableObject
    {

        private TModel model;
        public TModel Model
        {
            get => model;
            set => SetProperty(ref model, value);
        }

        public BaseViewModel(TModel model)
        {
            Model = model;
        }

        public BaseViewModel() : this(default(TModel)) { }

    }

    public class BaseViewModel : ObservableObject
    {
        public BaseViewModel() { }
    }
}