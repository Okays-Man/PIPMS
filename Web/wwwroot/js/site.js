$(document).ready(function () {
    if ($.validator) {
        function getTargetValue(element, params) {
            var form = $(element).closest('form');
            var target = form.find('[name$="' + params + '"]');
            if (target.length === 0) {
                target = $('#' + params);
            }
            return target.val();
        }

        $.validator.addMethod("lessthanproperty", function (value, element, params) {
            var targetValue = getTargetValue(element, params);
            if (!value || !targetValue) return true;
            return parseFloat(value) < parseFloat(targetValue);
        });

        $.validator.unobtrusive.adapters.add("lessthanproperty", ["comparison"], function (options) {
            options.rules["lessthanproperty"] = options.params.comparison;
            options.messages["lessthanproperty"] = options.message;
        });

        $.validator.addMethod("dategreaterthan", function (value, element, params) {
            var targetValue = getTargetValue(element, params);
            if (!value || !targetValue) return true;
            return new Date(value) > new Date(targetValue);
        });

        $.validator.unobtrusive.adapters.add("dategreaterthan", ["comparison"], function (options) {
            options.rules["dategreaterthan"] = options.params.comparison;
            options.messages["dategreaterthan"] = options.message;
        });

        $.validator.addMethod("mindate", function (value, element, params) {
            if (!value) return true;
            return new Date(value) >= new Date(params);
        });

        $.validator.unobtrusive.adapters.add("mindate", ["min"], function (options) {
            options.rules["mindate"] = options.params.min;
            options.messages["mindate"] = options.message;
        });

        $.validator.addMethod("yearbuiltrange", function (value, element, params) {
            if (!value) return true;
            var year = parseInt(value, 10);
            return year >= parseInt(params.min) && year <= parseInt(params.max);
        });

        $.validator.unobtrusive.adapters.add("yearbuiltrange", ["min", "max"], function (options) {
            options.rules["yearbuiltrange"] = { min: options.params.min, max: options.params.max };
            options.messages["yearbuiltrange"] = options.message;
        });
    }
});