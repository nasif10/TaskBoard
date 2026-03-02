// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
"use strict";

var connection = new signalR.HubConnectionBuilder().withUrl("/chatHub").build();

connection.start().catch(function (err) {
    console.error(err.toString());
});

$(document).on("ajaxStart", function () {
	$("#loader").show();
});

$(document).on("ajaxStop", function () {
	$("#loader").hide();
});

function Toast(heading, text, icon) {
	$.toast({
		heading: heading,
		text: text,
		showHideTransition: 'slide',
		icon: icon,
		position: 'top-right',
		stack: false
	});
}