using ModelsDTO.Model;

namespace Application
{
    public interface IGerenciador
    {
        public string CriarTarefa(TarefaDTO tarefa);
        public List<string> BuscarTarefas();
        public void DeletarTarefa(int id);
    }
}
