import type { GuideItem } from '../types';

export const statisticsManual: GuideItem[] = [
	{
		label: '1',
		title: 'Introduktion',
		content:
			'Välkommen till statistiksidan. Här kan du se statistik över dina registrerade timmar, samt din flextid och övertid. Du navigerar i denna manual genom att klicka på pilknapparna eller på navigeringsprickarna längst ned.'
	},
	{
		label: '2',
		title: 'Navigera',
		content:
			"Du kan välja att se statistik för alla uppgifter eller specifika uppgifter genom att markera dem i rutan 'Uppgifter'.",
		src: '/manual/statistics/statistics_change_task.gif',
		alt: 'bild1'
	},
	{
		label: '3',
		title: 'Navigera',
		content:
			'Du kan välja vilket år du vill se statistik för genom att använda pilknapparna uppe till vänster.',
		src: '/manual/statistics/statistics_year.gif',
		alt: 'bild1'
	},
	{
		label: '4',
		title: 'Information',
		content:
			'Du kan se specifik information om en viss månad genom att hålla muspekaren över den motsvarande stapeln.',
		src: '/manual/statistics/statistics_info.gif',
		alt: 'bild1'
	},
	{
		label: '4',
		title: 'Information',
		content: 'Du kan se dina totalt arbetade timmar samt din flextid/övertid under diagrammet.',
		src: '/manual/statistics/statistics_total.gif',
		alt: 'bild1'
	},
	{
		label: '5',
		title: 'Sammanfattning',
		content:
			'Du har nu gått igenom manualen för rapportsidan. Du kan gärna gå igenom den igen eller stänga den genom att klicka på krysset uppe i högra hörnet.'
	}
];
