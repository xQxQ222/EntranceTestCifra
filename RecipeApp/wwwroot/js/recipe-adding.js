$(document).ready(function () {
    let ingredientIndex = 0;

    // Добавление ингредиента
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

    // Валидация формы перед отправкой
    $('#recipeForm').submit(function () {
        if ($('#ingredientsTable tbody tr').length === 0) {
            alert('Добавьте хотя бы один ингредиент!');
            return false;
        }
    });
});
