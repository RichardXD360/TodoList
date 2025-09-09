const urlApi = 'https://localhost:7006/api/controller';

document.addEventListener('DOMContentLoaded', async () => {
    await BuscarTarefas();
});

$('#adicionar-tarefa').click(async () => {
    const tituloTarefa = $('#titulo-tarefa').val();
    if (tituloTarefa != null) {
        await axios.post(`${urlApi}/CriarTarefa`, {
            titulo: tituloTarefa,
            descricao: "",
            status: 1
        }).then(res => {
            if (res.status === 200) {
                BuscarTarefas();
            }
        }).catch(err => {

        })
    }
});

async function BuscarTarefas() {
    const show_tarefa = document.querySelector('#show-tarefas');

    show_tarefa.innerHTML = "";

    const res = await axios.get(`${urlApi}/BuscarTarefas`);
    if (!res || !res.data) { return }

    for (let i = 0; i < res.data.length; i += 2) {
        let id = res.data[i];
        let titulo = res.data[i + 1];
        let task = document.createElement('div');
        task.innerHTML = `
        <div
               class="d-block text-decoration-none text-dark p-3 mb-2"
               style="
               background-color: #f8f9fa;
               border-radius: 8px;
               box-shadow: 0 2px 5px rgba(0,0,0,0.5);
               width: calc(100% - 5px);
             "
             draggable="true">
        <a style="text-decoration: none; color: black" href="https://localhost:7109/DetalhesTask/${id}">
            ${titulo}
         </a>
         <button class="btn btn-danger"></button>
         <div>
        `;
        show_tarefa.appendChild(task);
    }
}

function DeletarTask(taskId) {

}