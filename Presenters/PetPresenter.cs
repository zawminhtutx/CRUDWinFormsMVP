using CRUDWinFormsMVP.Models;
using CRUDWinFormsMVP.Views;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRUDWinFormsMVP.Presenters
{
    public class PetPresenter
    {
        //Fields
        private IPetView view;
        private IPetRepository repository;
        private BindingSource petBindingSource;
        private IEnumerable<PetModel>? petList;

        //Constructor
        public PetPresenter(IPetView view, IPetRepository repository)

        {
            this.petBindingSource = new BindingSource();
            this.view = view;
            this.repository = repository;
            //Subscribe to event handler methods to view events
            this.view.SearchEvent += SearchPet;
            this.view.AddNewEvent += AddNewPet;
            this.view.EditEvent += LoadSelectedPetToEdit;
            this.view.DeleteEvent += DeleteSelectedPet;
            this.view.SaveEvent += SavePet;
            this.view.CancelEvent += CancelAction;

            //Set Pet binding source
            this.view.SetPetListBindingSource(petBindingSource);
            LoadAllPetList();
            //Show View
            this.view.Show();
        }

        //Methods
        private void LoadAllPetList()
        {
            petList = repository.GetAll();
            petBindingSource.DataSource = petList;//Set data source
        }


        private void SearchPet(object? sender, EventArgs e)
        {
            bool emptyValue = string.IsNullOrWhiteSpace(this.view.SerchValue);
            if (emptyValue == false)
                petList = repository.GetByValue(this.view.SerchValue);
            else petList = repository.GetAll();
            petBindingSource.DataSource = petList;
        }
       
        private void CleanviewFields()
        {
            view.PetId = "0";
            view.PetName ="";
            view.PetType ="";
            view.PetColor = "";
        }
        private void CancelAction(object? sender, EventArgs e)
        {
            CleanviewFields();
        }
        private void DeleteSelectedPet(object? sender, EventArgs e)
        {
            try
            {
                var pet = (PetModel)petBindingSource.Current;
                repository.Delete(pet.Id);
                view.IsSuccessful = true;
                view.Message = "Pet deleted successfuly";
                LoadAllPetList();

            } 
            catch (Exception ex)
            { 
                view.IsSuccessful= false;
                view.Message = "An error ocurred, could not deleted" + ex.Message;
            }
         
        }

        private void AddNewPet(object? sender, EventArgs e)
        {
            view.IsEdit = false;
            CleanviewFields();
        }
        private void LoadSelectedPetToEdit(object? sender, EventArgs e)
        {
            var pet = (PetModel)petBindingSource.Current;
            view.PetId = pet.Id.ToString();
            view.PetName = pet.Name;
            view.PetType = pet.Type;
            view.PetColor = pet.Colour;
            view.IsEdit = true;
        }
        private void SavePet(object? sender, EventArgs e)
        {
            
            var model = new PetModel
            {
                Id = Convert.ToInt32(view.PetId),
                Name = view.PetName,
                Type = view.PetType,
                Colour = view.PetColor
            };
            try
            {
                new Common.ModelDataValidation().Validate(model);
                if (view.IsEdit)//Edit model
                {
                    repository.Edit(model);
                    view.Message = "Pet edited successfuly";
                }
                else //Add new model
                {
                    repository.Add(model);
                    view.Message = "Pet added successfuly";
                }
                view.IsSuccessful = true;
                LoadAllPetList();
                CleanviewFields();
            }
            catch (Exception ex)
            {
                view.IsSuccessful = false;
                view.Message = ex.Message;
            }


        }

    }
}
