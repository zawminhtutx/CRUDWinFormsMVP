using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace CRUDWinFormsMVP.Views
{
    public interface IPetView
    {
        //Properties Fields
        string PetId { get;set; }
        string PetName { get; set; } 
        String PetType { get; set; }
        string PetColor { get; set; }

        String SerchValue { get; set; }
        bool IsEdit { get; set; }
        bool IsSuccessful { get; set; }

        string Message { get; set; }

        //Event
        event EventHandler SearchEvent;
        event EventHandler AddNewEvent;
        event EventHandler EditEvent;
        event EventHandler DeleteEvent;
        event EventHandler SaveEvent;
        event EventHandler CancelEvent;

        //Methods
        void SetPetListBindingSource(BindingSource petList);
        void Show();//Optional

    }
}
