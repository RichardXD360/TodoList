using ModelsDTO.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application
{
    public interface IConfig
    {
        public void DB_Insert(TarefaDTO tarefa);
        public List<string> DB_Select_All_Tasks();
        public void DB_Delete_Task(int id);
    }
}
