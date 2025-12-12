using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiApp1.apiCalls;
using MauiApp1.model;
using Microsoft.Maui.Controls.Shapes;
using models.Dtos;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace MauiApp1.viewModel
{
    public partial class GoalsViewModel:ObservableObject
    {
        string? id;
        int trash = 0;


        [ObservableProperty]
        ICommand taskBtn;

        List<string> totalTasks = new List<string>();


        [ObservableProperty]
        bool addBtnVisible = false;

        [ObservableProperty]
        string btnText= "+ Add Goals";

        [ObservableProperty]
        bool isEditing = false;

        int totalTask = 0;

        [ObservableProperty]
        ObservableCollection<TaskList> borderContext= new();

         updateData postApi = new updateData();
        public const string auth_token = "auth_token";

        [RelayCommand]
        public async Task addingTasks()
        {
                TaskBtn= addMoreTasksCommand;
                var apiForRetrieve = new retrieveData();
                UserTasks currentTasks = await apiForRetrieve.retrieveUserTasks();
        }

        [RelayCommand]
        public void addMoreTasks()
        {
            IsEditing = true;
           AddBtnVisible = true;

            BtnText= "Done";
            TaskBtn = addedMoreTasksCommand;

        }
        [RelayCommand]
        public void addOneMoreTask()
        {
            BorderContext.Add(new TaskList { Goal = "" });

        }

        [RelayCommand]
        public async void deleteTask(TaskList task)
        {
            BorderContext.Remove(task);
            totalTasks.Clear();

            foreach (var item in BorderContext)
            {
                totalTasks.Add(item.Goal!);
            }
            userDetails updatedUserData = new();
            if (detailsPage.currentUser?.id is not null)
            {
                updatedUserData.id = detailsPage.currentUser?.id;
            }
            else
            {
                updatedUserData.id = id;
            }
            updatedUserData.tasks = totalTasks;
            await postApi.updateUserInfo(updatedUserData);
            detailsPage.currentUser.tasks = totalTasks;

        }

        [RelayCommand]
        public void MarkAsCompleted(TaskList task)
        {
            task.BgColor = task.BgColor == "transparent" ? "LightGreen" : "transparent";

        }

        [RelayCommand]
        public async Task addedMoreTasks()
        {
            foreach (var item in BorderContext)
            {
                if (string.IsNullOrWhiteSpace(item.Goal))
                {
                    trash++;
                   await Application.Current.MainPage.DisplayAlert("error", "please fill up all tasks", "OK");
                }
            }
            if (trash == 0)
            {

                BtnText = "+ Add Goals";
                TaskBtn = addMoreTasksCommand;

                AddBtnVisible = false;

                IsEditing = false;


                totalTasks.Clear();

                foreach (var item  in BorderContext)
                {
                    totalTasks.Add(item.Goal!);
                }
                userDetails updatedUserData = new();
                if (detailsPage.currentUser?.id is not null)
                {
                        updatedUserData.id = detailsPage.currentUser?.id;
                }
                else
                { 
                    updatedUserData.id = id;
                }
                    updatedUserData.tasks = totalTasks;
                await postApi.updateUserInfo(updatedUserData);
                detailsPage.currentUser.tasks = totalTasks;
            }

            trash = 0;
        }


    
        public partial class TaskList: ObservableObject
        {
            [ObservableProperty]
            public string? goal;



            [ObservableProperty]
            public string? bgColor;

        }

    }

}
