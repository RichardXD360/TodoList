using Microsoft.AspNetCore.Mvc;
using Application;
using ModelsDTO.Model;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/controller")]

    public class ToDoListaController: ControllerBase
    {
        private readonly IGerenciador _gerenciador;
        public ToDoListaController(IGerenciador gerenciador)
        {
            _gerenciador = gerenciador;
        }

        [HttpGet("BuscarTarefas")]
        public List<string> BuscarListas()
        {
            List<string> tasks = _gerenciador.BuscarTarefas();
            return tasks;
        }

        [HttpPost("CriarTarefa")]
        public string CriarTarefa([FromBody] TarefaDTO tarefa)
        {
            _gerenciador.CriarTarefa(tarefa);
            return "Sucesso";
        }

        [HttpPost("DeletarTarefa")]
        public void DeletarTarefa(int id)
        {
            _gerenciador.DeletarTarefa(id);
        }
    }
}
