import type { GuideItem } from '../types';

export const taskManual: GuideItem[] = [
	{
		label: '1',
		title: 'Introduktion',
		content:
			'Välkommen till uppgiftssidan. Här får du en översikt över de uppgifter du är medlem i, vilka medlemmar som ingår i varje uppgift samt allmän information om dina uppgifter. Du navigerar i denna manual genom att klicka på pilknapparna eller på navigeringsprickarna längst ned.'
	},
	{
		label: '2',
		title: 'Navigera',
		content:
			'I denna tabell visas de uppgifter du är medlem i som rader. Du kan filtrera mellan aktiva, arkiverade eller alla uppgifter, samt söka efter uppgifter baserat på namn.',
		src: '/manual/task/task_navigate_buttons.gif',
		alt: 'bild1'
	},
	{
		label: '3',
		title: 'Navigera',
		content: 'Du kan sortera tabellen genom att klicka på kolumnrubrikerna.',
		src: '/manual/task/task_navigate_sort.gif',
		alt: 'bild2'
	},
	{
		label: '4',
		title: 'Favorisera',
		content:
			'Du kan favorisera en uppgift genom att klicka på stjärnan bredvid uppgiften. Klicka på stjärnan igen för att avfavorisera. Favoriserade uppgifter visas högst upp på tidsrapporteringssidan.',

		src: '/manual/task/task_favorite.gif',
		alt: 'bild3'
	},
	{
		label: '5',
		title: 'Uppgiftsinformation',
		content:
			'Genom att klicka på en uppgift kan du se allmän information om den samt vilka medlemmar som tillhör uppgiften.',

		src: '/manual/task/task_task.gif',
		alt: 'bild4'
	},
	{
		label: '6',
		title: 'Sammanfattning',
		content:
			'Du har nu gått igenom manualen för uppgiftssidan. Du kan gärna gå igenom den igen eller stänga den genom att klicka på krysset uppe i högra hörnet.'
	}
];
