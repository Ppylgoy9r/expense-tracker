document.querySelectorAll("[data-select-all]").forEach((button) => {
  button.addEventListener("click", () => {
    const fieldset = button.closest("fieldset");
    fieldset?.querySelectorAll("input[type='checkbox']").forEach((checkbox) => {
      checkbox.checked = true;
    });
  });
});
