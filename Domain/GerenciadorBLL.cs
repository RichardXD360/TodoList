using Application;
using ModelsDTO.Model;

namespace Domain
{
    public class GerenciadorBLL: IGerenciador
    {
        private readonly IConfig _config;
        public GerenciadorBLL(IConfig config)
        {
            _config = config;
        }
        public string CriarTarefa(TarefaDTO tarefa)
        {
            if(tarefa == null || string.IsNullOrEmpty(tarefa.Titulo) || tarefa.Titulo.Length > 24 || tarefa.Titulo == null || tarefa.Descricao.Length > 120)
            {
                return "Campos constam nulos ou acima do limite de caracteres, favor verificar.";
            };
            _config.DB_Insert(tarefa);
            return "Sucesso ao criar nova tarefa";
        }
        public List<string> BuscarTarefas()
        {
            List<string> tasks = _config.DB_Select_All_Tasks();
            return tasks;
        }

        public void DeletarTarefa(int id)
        {
            _config.DB_Delete_Task(id);
        }
    }
}
