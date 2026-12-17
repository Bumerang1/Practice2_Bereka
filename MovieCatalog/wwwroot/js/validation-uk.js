if (window.jQuery && jQuery.validator) {
    jQuery.extend(jQuery.validator.messages, {
        required: "Заповніть це поле.",
        number: "Введіть число.",
        date: "Введіть коректну дату.",
        digits: "Введіть лише цифри.",
        range: jQuery.validator.format("Введіть значення від {0} до {1}."),
        maxlength: jQuery.validator.format("Не більше {0} символів.")
    });
}
