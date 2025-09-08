$(document).ready(function () {

    let products = [];
    let measurents = [];
    let ingredientIndex = 0;

    $('#addIngredientBtn').click(function () {
        let template = $('#ingredientRowTemplate').html();
        template = template.replace(/#index#/g, ingredientIndex);
        $('#ingredientsTable tbody').append(template);
        ingredientIndex++;
    });

    // Удаление ингредиента
    $('#ingredientsTable').on('click', '.deleteIngredientBtn', function () {
        $(this).closest('tr').remove();
    });

    function addIngredientRow() {
        let rowHtml = `
        <tr>
            <td>
                <select name="Ingredients[${ingredientIndex}].ProductId" required>
                    ${products.map(p => `<option value="${p.id}">${p.name}</option>`).join("")}
                </select>
            </td>
            <td>
                <select name="Ingredients[${ingredientIndex}].MeasurentTypeId" required>
                    ${measurents.map(m => `<option value="${m.id}">${m.name}</option>`).join("")}
                </select>
            </td>
            <td>
                <input type="number" name="Ingredients[${ingredientIndex}].ProductQuantity" value="1" min="1" required />
            </td>
            <td>
                <button type="button" class="deleteIngredientBtn">Удалить</button>
            </td>
        </tr>
    `;

        $("#ingredientsTable tbody").append(rowHtml);
        ingredientIndex++;
    }
});
