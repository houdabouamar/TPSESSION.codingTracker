using TodoSession.Models;
using TodoSession.ViewModels;


namespace TodoSession.Mappers
{
    public class TodoMapper
    {
        //class son att  ---> static 
        public static Todo GetTodoFromTodoAddVM(TodoAddVM vm)
        {
            return new Todo
            {
                libelle = vm.libelle,
                description = vm.description,
                datelimite = vm.datelimite,
                statut = vm.statut
            };
        }

        // Méthode 1 : Pour afficher le formulaire Edit (Todo -> TodoEditVM)
        public static TodoEditVM GetTodoEditVMFromTodo(Todo todo)
        {
            return new TodoEditVM
            {
                Id = todo.Id,
                libelle = todo.libelle,
                description = todo.description,
                datelimite = todo.datelimite,
                statut = todo.statut
            };
        }

        // Méthode 2 : Pour mettre à jour le Todo depuis le formulaire (TodoEditVM -> Todo)
        public static void UpdateTodoFromEditVM(Todo todo, TodoEditVM vm)
        {
            todo.libelle = vm.libelle;
            todo.description = vm.description;
            todo.datelimite = vm.datelimite;
            todo.statut = vm.statut;
        }
    }
}